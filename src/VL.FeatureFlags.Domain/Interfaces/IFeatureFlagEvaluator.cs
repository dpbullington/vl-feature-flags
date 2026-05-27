using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.Interfaces;

/// <summary>
/// Evaluates a resolved <see cref="FeatureFlag"/> against a <see cref="UserContext"/>,
/// walking the flag's targeting rules in priority order.
/// </summary>
/// <remarks>
/// This interface operates at the <em>domain</em> level: it receives an already-loaded
/// <see cref="FeatureFlag"/> aggregate. Repository look-up and unknown-flag handling belong
/// to the application-layer <c>IFeatureFlagService</c>.
/// </remarks>
public interface IFeatureFlagEvaluator
{
    /// <summary>
    /// Evaluates <paramref name="flag"/> for <paramref name="context"/> and returns the
    /// resolved value with its reason.
    /// </summary>
    /// <param name="flag">The feature flag to evaluate. Must not be <see langword="null"/>.</param>
    /// <param name="context">The user context to evaluate against. Must not be <see langword="null"/>.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <returns>An <see cref="EvaluationResult"/> describing the resolved value and reason.</returns>
    Task<EvaluationResult> EvaluateAsync(
        FeatureFlag flag,
        UserContext context,
        CancellationToken cancellationToken = default);
}
