using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VL.FeatureFlags.Domain.Abstractions;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.ValueObjects;
using VL.FeatureFlags.Infrastructure.Serialization;

namespace VL.FeatureFlags.Infrastructure.Repositories;

/// <summary>
/// Persists feature flags as a JSON file on disk.
/// Suitable for single-node deployments, development, and Lambda functions that load
/// configuration from the deployment package or a mounted volume.
/// </summary>
/// <remarks>
/// All operations load the JSON file from disk on each call; no in-memory cache is maintained.
/// For high-read scenarios, wrap this repository with a caching decorator.
/// </remarks>
public sealed class JsonFileFeatureFlagRepository : FeatureFlagRepositoryBase
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _filePath;
    private readonly ILogger<JsonFileFeatureFlagRepository> _logger;
    private readonly SemaphoreSlim _fileLock = new(1, 1);

    /// <summary>
    /// Initialises the repository with a configured file path.
    /// </summary>
    /// <param name="options">Options containing the path to the JSON configuration file.</param>
    /// <param name="logger">Logger for diagnostic output.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="options"/> or <paramref name="logger"/> is <see langword="null"/>.
    /// </exception>
    public JsonFileFeatureFlagRepository(
        IOptions<JsonFileRepositoryOptions> options,
        ILogger<JsonFileFeatureFlagRepository> logger)
    {
        ArgumentNullException.ThrowIfNull(options, nameof(options));
        ArgumentNullException.ThrowIfNull(logger, nameof(logger));

        ArgumentException.ThrowIfNullOrWhiteSpace(options.Value.FilePath, nameof(options.Value.FilePath));
        _filePath = options.Value.FilePath;
        _logger = logger;
    }

    /// <inheritdoc />
    public override async Task<FeatureFlag?> FindByKeyAsync(
        FlagKey key,
        CancellationToken cancellationToken = default)
    {
        var store = await LoadAsync(cancellationToken).ConfigureAwait(false);
        var record = store.Flags.FirstOrDefault(
            f => string.Equals(f.Key, key.Value, StringComparison.OrdinalIgnoreCase));
        return record is null ? null : FlagMapper.ToDomain(record);
    }

    /// <inheritdoc />
    public override async Task<IReadOnlyCollection<FeatureFlag>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var store = await LoadAsync(cancellationToken).ConfigureAwait(false);
        return store.Flags.Select(FlagMapper.ToDomain).ToList().AsReadOnly();
    }

    /// <inheritdoc />
    public override async Task SaveAsync(
        FeatureFlag flag,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(flag, nameof(flag));

        await _fileLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var store = await LoadCoreAsync(cancellationToken).ConfigureAwait(false);
            var existing = store.Flags.FindIndex(
                f => string.Equals(f.Key, flag.Key.Value, StringComparison.OrdinalIgnoreCase));

            var record = FlagMapper.ToRecord(flag);
            if (existing >= 0)
                store.Flags[existing] = record;
            else
                store.Flags.Add(record);

            await PersistAsync(store, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _fileLock.Release();
        }
    }

    /// <inheritdoc />
    public override async Task<bool> DeleteAsync(
        FlagKey key,
        CancellationToken cancellationToken = default)
    {
        await _fileLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var store = await LoadCoreAsync(cancellationToken).ConfigureAwait(false);
            var index = store.Flags.FindIndex(
                f => string.Equals(f.Key, key.Value, StringComparison.OrdinalIgnoreCase));

            if (index < 0) return false;

            store.Flags.RemoveAt(index);
            await PersistAsync(store, cancellationToken).ConfigureAwait(false);
            return true;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    // ── Private helpers ────────────────────────────────────────────────────────

    /// <summary>
    /// Loads the store from disk (without acquiring the lock — callers must handle locking).
    /// </summary>
    private async Task<Serialization.FlagStore> LoadAsync(CancellationToken cancellationToken)
    {
        await _fileLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await LoadCoreAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _fileLock.Release();
        }
    }

    /// <summary>
    /// Reads and deserialises the JSON file. Returns an empty store if the file does not exist.
    /// Must be called while holding <c>_fileLock</c>.
    /// </summary>
    private async Task<Serialization.FlagStore> LoadCoreAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_filePath))
        {
            _logger.LogInformation(
                "Feature flag file not found at '{Path}'. Starting with an empty store.", _filePath);
            return new Serialization.FlagStore();
        }

        await using var stream = File.OpenRead(_filePath);
        var store = await JsonSerializer.DeserializeAsync<Serialization.FlagStore>(
            stream, JsonOptions, cancellationToken).ConfigureAwait(false);
        return store ?? new Serialization.FlagStore();
    }

    /// <summary>
    /// Serialises <paramref name="store"/> and writes it to disk atomically via a temp file.
    /// Must be called while holding <c>_fileLock</c>.
    /// </summary>
    private async Task PersistAsync(Serialization.FlagStore store, CancellationToken cancellationToken)
    {
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        var tempPath = _filePath + ".tmp";
        await using (var stream = File.Create(tempPath))
        {
            await JsonSerializer.SerializeAsync(stream, store, JsonOptions, cancellationToken)
                .ConfigureAwait(false);
        }

        File.Move(tempPath, _filePath, overwrite: true);
    }
}
