using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.Interfaces;

/// <summary>
/// Evaluates a single <see cref="RuleCondition"/> against a <see cref="UserContext"/>.
/// Multiple implementations form a strategy chain inside the infrastructure evaluator,
/// one per condition type (attribute comparison, percentage rollout, etc.).
/// </summary>
public interface IRuleConditionEvaluator
{
    /// <summary>
    /// Determines whether this evaluator can handle the given <paramref name="condition"/> type.
    /// </summary>
    /// <param name="condition">The condition to inspect.</param>
    /// <returns>
    /// <see langword="true"/> if this evaluator handles the condition; <see langword="false"/> otherwise.
    /// </returns>
    bool CanEvaluate(RuleCondition condition);

    /// <summary>
    /// Evaluates <paramref name="condition"/> for the given <paramref name="context"/> and
    /// <paramref name="flagKey"/>.
    /// </summary>
    /// <param name="condition">The condition data to evaluate. Must be a type handled by <see cref="CanEvaluate"/>.</param>
    /// <param name="context">The user context.</param>
    /// <param name="flagKey">
    /// The key of the flag being evaluated; used by percentage-rollout conditions to compute
    /// a stable hash that is unique per flag per user.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the condition matches the context; <see langword="false"/> otherwise.
    /// </returns>
    bool Evaluate(RuleCondition condition, UserContext context, FlagKey flagKey);
}
