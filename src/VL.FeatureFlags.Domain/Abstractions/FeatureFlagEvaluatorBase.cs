using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.Interfaces;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.Abstractions;

/// <summary>
/// Provides the skeleton algorithm for feature-flag evaluation, encapsulating the
/// disabled-flag and default-value short-circuits so concrete evaluators only need to
/// implement <see cref="EvaluateRulesAsync"/>.
/// </summary>
public abstract class FeatureFlagEvaluatorBase : IFeatureFlagEvaluator
{
    /// <summary>
    /// Evaluates the flag by first checking whether it is enabled, then delegating to
    /// <see cref="EvaluateRulesAsync"/> for rule-based resolution.
    /// Returns the flag's <c>DefaultValue</c> if disabled or if no rule matches.
    /// </summary>
    /// <inheritdoc />
    public async Task<EvaluationResult> EvaluateAsync(
        FeatureFlag flag,
        UserContext context,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(flag, nameof(flag));
        ArgumentNullException.ThrowIfNull(context, nameof(context));

        if (!flag.IsEnabled)
            return EvaluationResult.Disabled(flag.Key, flag.DefaultValue);

        var ruleResult = await EvaluateRulesAsync(flag, context, cancellationToken)
            .ConfigureAwait(false);

        return ruleResult ?? EvaluationResult.Default(flag.Key, flag.DefaultValue);
    }

    /// <summary>
    /// When overridden in a derived class, walks the flag's targeting rules in priority order
    /// and returns the first matching result, or <see langword="null"/> if no rule matches.
    /// </summary>
    /// <param name="flag">The enabled feature flag whose rules are to be evaluated.</param>
    /// <param name="context">The user context to match against.</param>
    /// <param name="cancellationToken">Propagates notification that the operation should be cancelled.</param>
    /// <returns>
    /// An <see cref="EvaluationResult"/> for the first matching rule, or <see langword="null"/>
    /// if no rule matches.
    /// </returns>
    protected abstract Task<EvaluationResult?> EvaluateRulesAsync(
        FeatureFlag flag,
        UserContext context,
        CancellationToken cancellationToken);
}
