using System.Collections.Concurrent;
using VL.FeatureFlags.Domain.Abstractions;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Infrastructure.Repositories;

/// <summary>
/// Thread-safe, in-memory implementation of <see cref="Domain.Interfaces.IFeatureFlagRepository"/>.
/// Suitable for unit tests, in-process embedding, serverless cold-start scenarios, and
/// applications that seed flags programmatically at startup.
/// </summary>
/// <remarks>
/// Data does not survive process restarts. For persistent storage, use
/// <see cref="JsonFileFeatureFlagRepository"/> or a custom database-backed implementation.
/// </remarks>
public sealed class InMemoryFeatureFlagRepository : FeatureFlagRepositoryBase
{
    private readonly ConcurrentDictionary<string, FeatureFlag> _store = new(
        StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Initialises an empty repository.
    /// </summary>
    public InMemoryFeatureFlagRepository() { }

    /// <summary>
    /// Initialises the repository with a pre-loaded set of flags, useful for seeding from
    /// configuration at startup.
    /// </summary>
    /// <param name="initialFlags">The flags to seed the store with.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="initialFlags"/> is <see langword="null"/>.
    /// </exception>
    public InMemoryFeatureFlagRepository(IEnumerable<FeatureFlag> initialFlags)
    {
        ArgumentNullException.ThrowIfNull(initialFlags, nameof(initialFlags));
        foreach (var flag in initialFlags)
            _store[flag.Key.Value] = flag;
    }

    /// <inheritdoc />
    public override Task<FeatureFlag?> FindByKeyAsync(
        FlagKey key,
        CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(key.Value, out var flag);
        return Task.FromResult<FeatureFlag?>(flag);
    }

    /// <inheritdoc />
    public override Task<IReadOnlyCollection<FeatureFlag>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<FeatureFlag> result = _store.Values.ToList().AsReadOnly();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public override Task SaveAsync(
        FeatureFlag flag,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(flag, nameof(flag));
        _store[flag.Key.Value] = flag;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public override Task<bool> DeleteAsync(
        FlagKey key,
        CancellationToken cancellationToken = default)
    {
        var removed = _store.TryRemove(key.Value, out _);
        return Task.FromResult(removed);
    }

    /// <summary>
    /// Optimised existence check that avoids the full object allocation of <see cref="FindByKeyAsync"/>.
    /// </summary>
    /// <inheritdoc />
    public override Task<bool> ExistsAsync(
        FlagKey key,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(_store.ContainsKey(key.Value));
}
