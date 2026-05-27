using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Entities;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Application.Interfaces;

/// <summary>
/// Provides CRUD operations for <see cref="FeatureFlag"/> aggregates.
/// Separating reads (evaluation) from writes (commands) keeps the evaluation hot-path
/// free of mutation concerns and makes both easier to reason about independently.
/// </summary>
public interface IFeatureFlagCommandService
{
    /// <summary>
    /// Creates and persists a new <see cref="FeatureFlag"/>.
    /// </summary>
    /// <param name="key">The unique flag key.</param>
    /// <param name="defaultValue">The value returned when no rule matches.</param>
    /// <param name="description">Optional description of the flag's purpose.</param>
    /// <param name="isEnabled">Whether the flag is active on creation.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <returns>The newly created <see cref="FeatureFlag"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a flag with the same key already exists.</exception>
    Task<FeatureFlag> CreateAsync(
        FlagKey key,
        FlagValue defaultValue,
        string? description = null,
        bool isEnabled = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all flags from the repository.
    /// </summary>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <returns>A read-only collection of all flags.</returns>
    Task<IReadOnlyCollection<FeatureFlag>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a flag by key, or <see langword="null"/> if not found.
    /// </summary>
    /// <param name="key">The flag key.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    Task<FeatureFlag?> FindByKeyAsync(FlagKey key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a targeting rule to an existing flag.
    /// </summary>
    /// <param name="flagKey">The key of the flag to update.</param>
    /// <param name="rule">The rule to add.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <returns>The updated <see cref="FeatureFlag"/>.</returns>
    /// <exception cref="KeyNotFoundException">Thrown when the flag does not exist.</exception>
    Task<FeatureFlag> AddRuleAsync(
        FlagKey flagKey,
        TargetingRule rule,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a targeting rule from a flag.
    /// </summary>
    /// <param name="flagKey">The key of the flag to update.</param>
    /// <param name="ruleId">The ID of the rule to remove.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <returns>
    /// <see langword="true"/> if the rule was found and removed; <see langword="false"/> otherwise.
    /// </returns>
    /// <exception cref="KeyNotFoundException">Thrown when the flag does not exist.</exception>
    Task<bool> RemoveRuleAsync(
        FlagKey flagKey,
        Guid ruleId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Enables a flag so that its targeting rules are evaluated.
    /// </summary>
    /// <param name="flagKey">The flag to enable.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <exception cref="KeyNotFoundException">Thrown when the flag does not exist.</exception>
    Task EnableAsync(FlagKey flagKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Disables a flag; evaluations return the default value regardless of rules.
    /// </summary>
    /// <param name="flagKey">The flag to disable.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <exception cref="KeyNotFoundException">Thrown when the flag does not exist.</exception>
    Task DisableAsync(FlagKey flagKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Permanently deletes a flag.
    /// </summary>
    /// <param name="flagKey">The flag to delete.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <returns>
    /// <see langword="true"/> if the flag existed and was deleted; <see langword="false"/> otherwise.
    /// </returns>
    Task<bool> DeleteAsync(FlagKey flagKey, CancellationToken cancellationToken = default);
}
