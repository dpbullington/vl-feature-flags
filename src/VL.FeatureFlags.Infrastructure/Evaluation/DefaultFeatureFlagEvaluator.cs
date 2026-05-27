using VL.FeatureFlags.Domain.Abstractions;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.Interfaces;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Infrastructure.Evaluation;

/// <summary>
/// Default implementation of the flag evaluation pipeline.
/// Extends <see cref="FeatureFlagEvaluatorBase"/> by injecting a chain of
/// <see cref="IRuleConditionEvaluator"/> strategies — one per condition type — and
/// walking the flag's targeting rules in priority order until one matches.
/// </summary>
public sealed class DefaultFeatureFlagEvaluator : FeatureFlagEvaluatorBase
{
    private readonly IReadOnlyList<IRuleConditionEvaluator> _conditionEvaluators;

    /// <summary>
    /// Initialises the evaluator with an ordered list of condition-evaluator strategies.
    /// </summary>
    /// <param name="conditionEvaluators">
    /// The strategies available to evaluate individual rule conditions.
    /// Conditions are matched to strategies via <see cref="IRuleConditionEvaluator.CanEvaluate"/>.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="conditionEvaluators"/> is <see langword="null"/>.
    /// </exception>
    public DefaultFeatureFlagEvaluator(IEnumerable<IRuleConditionEvaluator> conditionEvaluators)
    {
        ArgumentNullException.ThrowIfNull(conditionEvaluators, nameof(conditionEvaluators));
        _conditionEvaluators = conditionEvaluators.ToList().AsReadOnly();
    }

    /// <summary>
    /// Iterates the flag's rules (already sorted by priority ascending) and returns the first match.
    /// </summary>
    /// <inheritdoc />
    protected override Task<EvaluationResult?> EvaluateRulesAsync(
        FeatureFlag flag,
        UserContext context,
        CancellationToken cancellationToken)
    {
        foreach (var rule in flag.Rules)
        {
            var evaluator = _conditionEvaluators.FirstOrDefault(e => e.CanEvaluate(rule.Condition));

            if (evaluator is null)
                continue; // Unknown condition type — skip rather than error

            if (!evaluator.Evaluate(rule.Condition, context, flag.Key))
                continue;

            var reason = rule.Condition is Domain.ValueObjects.PercentageRolloutCondition
                ? EvaluationReason.PercentageRollout
                : EvaluationReason.TargetingRuleMatch;

            return Task.FromResult<EvaluationResult?>(
                new EvaluationResult(flag.Key, rule.ReturnValue, reason, rule.Description));
        }

        return Task.FromResult<EvaluationResult?>(null);
    }
}
