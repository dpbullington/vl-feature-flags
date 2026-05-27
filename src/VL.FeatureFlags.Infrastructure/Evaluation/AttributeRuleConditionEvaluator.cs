using VL.FeatureFlags.Domain.Abstractions;
using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Infrastructure.Evaluation;

/// <summary>
/// Evaluates <see cref="AttributeCondition"/> targeting rules by comparing a named user attribute
/// against a configured value using the specified <see cref="AttributeOperator"/>.
/// All string comparisons are case-insensitive.
/// </summary>
public sealed class AttributeRuleConditionEvaluator : RuleConditionEvaluatorBase
{
    /// <summary>
    /// Returns <see langword="true"/> only for <see cref="AttributeCondition"/> instances.
    /// </summary>
    /// <inheritdoc />
    public override bool CanEvaluate(RuleCondition condition) => condition is AttributeCondition;

    /// <summary>
    /// Checks whether the user attribute named by the condition is present in <paramref name="context"/>
    /// and satisfies the condition's operator and value.
    /// Returns <see langword="false"/> if the attribute is absent from the context.
    /// </summary>
    /// <inheritdoc />
    protected override bool EvaluateCore(
        RuleCondition condition,
        UserContext context,
        FlagKey flagKey)
    {
        var ac = (AttributeCondition)condition;

        if (!context.TryGetAttribute(ac.AttributeName, out var attributeValue) ||
            attributeValue is null)
            return false;

        return ac.Operator switch
        {
            AttributeOperator.Equals =>
                string.Equals(attributeValue, ac.Value, StringComparison.OrdinalIgnoreCase),

            AttributeOperator.NotEquals =>
                !string.Equals(attributeValue, ac.Value, StringComparison.OrdinalIgnoreCase),

            AttributeOperator.Contains =>
                attributeValue.Contains(ac.Value, StringComparison.OrdinalIgnoreCase),

            AttributeOperator.StartsWith =>
                attributeValue.StartsWith(ac.Value, StringComparison.OrdinalIgnoreCase),

            AttributeOperator.EndsWith =>
                attributeValue.EndsWith(ac.Value, StringComparison.OrdinalIgnoreCase),

            AttributeOperator.In =>
                ac.Value
                  .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                  .Any(v => string.Equals(attributeValue, v, StringComparison.OrdinalIgnoreCase)),

            _ => false
        };
    }
}
