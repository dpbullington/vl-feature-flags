using VL.FeatureFlags.Domain.Abstractions;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Application.UnitTests.TestDoubles;

/// <summary>
/// In-memory test double for <see cref="VL.FeatureFlags.Domain.Interfaces.IFeatureFlagRepository"/>.
/// </summary>
internal sealed class FakeFeatureFlagRepository : FeatureFlagRepositoryBase
{
    private readonly Dictionary<string, FeatureFlag> _store = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Pre-populates the repository with flags.</summary>
    public void Seed(params FeatureFlag[] flags)
    {
        foreach (var flag in flags)
            _store[flag.Key.Value] = flag;
    }

    /// <summary>Gets the number of flags in the store.</summary>
    public int Count => _store.Count;

    public override Task<FeatureFlag?> FindByKeyAsync(FlagKey key, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(key.Value, out var flag);
        return Task.FromResult<FeatureFlag?>(flag);
    }

    public override Task<IReadOnlyCollection<FeatureFlag>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<FeatureFlag> result = _store.Values.ToList().AsReadOnly();
        return Task.FromResult(result);
    }

    public override Task SaveAsync(FeatureFlag flag, CancellationToken cancellationToken = default)
    {
        _store[flag.Key.Value] = flag;
        return Task.CompletedTask;
    }

    public override Task<bool> DeleteAsync(FlagKey key, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_store.Remove(key.Value));
    }
}
