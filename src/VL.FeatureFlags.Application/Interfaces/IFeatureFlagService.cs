using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Application.Interfaces;

/// <summary>
/// Orchestrates feature-flag evaluation end-to-end: locates the flag by name,
/// delegates to the domain evaluator, and guarantees a safe result even for unknown flags.
/// This is the primary entry point for application code that needs to evaluate flags.
/// </summary>
public interface IFeatureFlagService
{
    /// <summary>
    /// Evaluates the feature flag identified by <paramref name="flagName"/> for
    /// the given <paramref name="context"/>.
    /// </summary>
    /// <param name="flagName">
    /// The name (key) of the flag to evaluate. Case-insensitive.
    /// If no flag with this name exists, a safe default of Boolean <c>false</c> is returned
    /// with reason <c>FlagNotFound</c> — no exception is thrown.
    /// </param>
    /// <param name="context">The user context to evaluate against.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <returns>
    /// An <see cref="EvaluationResult"/> that is always populated — never <see langword="null"/>.
    /// </returns>
    Task<EvaluationResult> EvaluateAsync(
        string flagName,
        UserContext context,
        CancellationToken cancellationToken = default);
}
