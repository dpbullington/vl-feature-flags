using VL.FeatureFlags.Application.Abstractions;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Entities;
using VL.FeatureFlags.Domain.Interfaces;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Application.Services;

/// <summary>
/// Default implementation of the flag CRUD command service.
/// All mutations load the aggregate, apply domain logic, then persist via the repository.
/// </summary>
public sealed class FeatureFlagCommandService : FeatureFlagCommandServiceBase
{
    /// <summary>
    /// Initialises a new <see cref="FeatureFlagCommandService"/>.
    /// </summary>
    /// <param name="repository">The flag repository.</param>
    public FeatureFlagCommandService(IFeatureFlagRepository repository)
        : base(repository) { }

    /// <inheritdoc />
    public override async Task<FeatureFlag> CreateAsync(
        FlagKey key,
        FlagValue defaultValue,
        string? description = null,
        bool isEnabled = true,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(key, nameof(key));
        ArgumentNullException.ThrowIfNull(defaultValue, nameof(defaultValue));

        if (await Repository.ExistsAsync(key, cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException(
                $"A feature flag with key '{key}' already exists.");

        var flag = new FeatureFlag(key, defaultValue, description, isEnabled);
        await Repository.SaveAsync(flag, cancellationToken).ConfigureAwait(false);
        return flag;
    }

    /// <inheritdoc />
    public override Task<IReadOnlyCollection<FeatureFlag>> GetAllAsync(
        CancellationToken cancellationToken = default) =>
        Repository.GetAllAsync(cancellationToken);

    /// <inheritdoc />
    public override Task<FeatureFlag?> FindByKeyAsync(
        FlagKey key,
        CancellationToken cancellationToken = default) =>
        Repository.FindByKeyAsync(key, cancellationToken);

    /// <inheritdoc />
    public override async Task<FeatureFlag> AddRuleAsync(
        FlagKey flagKey,
        TargetingRule rule,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(rule, nameof(rule));
        var flag = await RequireByKeyAsync(flagKey, cancellationToken).ConfigureAwait(false);
        flag.AddRule(rule);
        await Repository.SaveAsync(flag, cancellationToken).ConfigureAwait(false);
        return flag;
    }

    /// <inheritdoc />
    public override async Task<bool> RemoveRuleAsync(
        FlagKey flagKey,
        Guid ruleId,
        CancellationToken cancellationToken = default)
    {
        var flag = await RequireByKeyAsync(flagKey, cancellationToken).ConfigureAwait(false);
        var removed = flag.RemoveRule(ruleId);
        if (removed)
            await Repository.SaveAsync(flag, cancellationToken).ConfigureAwait(false);
        return removed;
    }

    /// <inheritdoc />
    public override async Task EnableAsync(
        FlagKey flagKey,
        CancellationToken cancellationToken = default)
    {
        var flag = await RequireByKeyAsync(flagKey, cancellationToken).ConfigureAwait(false);
        flag.Enable();
        await Repository.SaveAsync(flag, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public override async Task DisableAsync(
        FlagKey flagKey,
        CancellationToken cancellationToken = default)
    {
        var flag = await RequireByKeyAsync(flagKey, cancellationToken).ConfigureAwait(false);
        flag.Disable();
        await Repository.SaveAsync(flag, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public override Task<bool> DeleteAsync(
        FlagKey flagKey,
        CancellationToken cancellationToken = default) =>
        Repository.DeleteAsync(flagKey, cancellationToken);
}
