using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Interfaces;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.Abstractions;

/// <summary>
/// Provides a base implementation of <see cref="IFeatureFlagRepository"/> that adds a default
/// <see cref="ExistsAsync"/> implementation on top of <see cref="FindByKeyAsync"/>.
/// Concrete repositories only need to implement the five core methods; <c>ExistsAsync</c> is
/// provided here and may be overridden for performance if the backing store supports it directly.
/// </summary>
public abstract class FeatureFlagRepositoryBase : IFeatureFlagRepository
{
    /// <inheritdoc />
    public abstract Task<FeatureFlag?> FindByKeyAsync(
        FlagKey key,
        CancellationToken cancellationToken = default);

    /// <inheritdoc />
    public abstract Task<IReadOnlyCollection<FeatureFlag>> GetAllAsync(
        CancellationToken cancellationToken = default);

    /// <inheritdoc />
    public abstract Task SaveAsync(
        FeatureFlag flag,
        CancellationToken cancellationToken = default);

    /// <inheritdoc />
    public abstract Task<bool> DeleteAsync(
        FlagKey key,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Default implementation: delegates to <see cref="FindByKeyAsync"/> and checks
    /// for a non-null result. Override when the backing store offers a cheaper existence check.
    /// </summary>
    /// <inheritdoc />
    public virtual async Task<bool> ExistsAsync(
        FlagKey key,
        CancellationToken cancellationToken = default)
    {
        var flag = await FindByKeyAsync(key, cancellationToken).ConfigureAwait(false);
        return flag is not null;
    }
}
