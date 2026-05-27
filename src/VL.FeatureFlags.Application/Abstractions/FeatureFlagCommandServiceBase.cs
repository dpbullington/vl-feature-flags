using VL.FeatureFlags.Application.Interfaces;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Entities;
using VL.FeatureFlags.Domain.Interfaces;
using VL.FeatureFlags.Domain.ValueObjects;
using TargetingRule = VL.FeatureFlags.Domain.Entities.TargetingRule;

namespace VL.FeatureFlags.Application.Abstractions;

/// <summary>
/// Provides shared repository access for concrete command-service implementations.
/// </summary>
public abstract class FeatureFlagCommandServiceBase : IFeatureFlagCommandService
{
    /// <summary>
    /// Gets the repository used to load and persist <see cref="FeatureFlag"/> aggregates.
    /// </summary>
    protected IFeatureFlagRepository Repository { get; }

    /// <summary>
    /// Initialises the base command service with the required repository.
    /// </summary>
    /// <param name="repository">The flag repository.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="repository"/> is <see langword="null"/>.
    /// </exception>
    protected FeatureFlagCommandServiceBase(IFeatureFlagRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository, nameof(repository));
        Repository = repository;
    }

    /// <inheritdoc />
    public abstract Task<FeatureFlag> CreateAsync(
        FlagKey key,
        FlagValue defaultValue,
        string? description = null,
        bool isEnabled = true,
        CancellationToken cancellationToken = default);

    /// <inheritdoc />
    public abstract Task<IReadOnlyCollection<FeatureFlag>> GetAllAsync(
        CancellationToken cancellationToken = default);

    /// <inheritdoc />
    public abstract Task<FeatureFlag?> FindByKeyAsync(
        FlagKey key,
        CancellationToken cancellationToken = default);

    /// <inheritdoc />
    public abstract Task<FeatureFlag> AddRuleAsync(
        FlagKey flagKey,
        TargetingRule rule,
        CancellationToken cancellationToken = default);

    /// <inheritdoc />
    public abstract Task<bool> RemoveRuleAsync(
        FlagKey flagKey,
        Guid ruleId,
        CancellationToken cancellationToken = default);

    /// <inheritdoc />
    public abstract Task EnableAsync(
        FlagKey flagKey,
        CancellationToken cancellationToken = default);

    /// <inheritdoc />
    public abstract Task DisableAsync(
        FlagKey flagKey,
        CancellationToken cancellationToken = default);

    /// <inheritdoc />
    public abstract Task<bool> DeleteAsync(
        FlagKey flagKey,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads a flag by key or throws <see cref="KeyNotFoundException"/> if it does not exist.
    /// Used by derived commands that require an existing flag.
    /// </summary>
    /// <param name="flagKey">The key to look up.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <returns>The loaded <see cref="FeatureFlag"/>.</returns>
    /// <exception cref="KeyNotFoundException">Thrown when no flag with the given key exists.</exception>
    protected async Task<FeatureFlag> RequireByKeyAsync(
        FlagKey flagKey,
        CancellationToken cancellationToken)
    {
        var flag = await Repository.FindByKeyAsync(flagKey, cancellationToken).ConfigureAwait(false);
        return flag ?? throw new KeyNotFoundException($"Feature flag '{flagKey}' was not found.");
    }
}
