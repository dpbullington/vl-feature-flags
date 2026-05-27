using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Entities;
using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Infrastructure.Serialization;

/// <summary>
/// Maps between <see cref="FeatureFlag"/> domain aggregates and their JSON storage records.
/// Centralising this mapping keeps both the domain and the repository clean of serialisation concerns.
/// </summary>
internal static class FlagMapper
{
    private const string AttributeConditionType = "AttributeCondition";
    private const string PercentageRolloutConditionType = "PercentageRolloutCondition";

    /// <summary>
    /// Maps a <see cref="FlagRecord"/> from storage into a <see cref="FeatureFlag"/> domain aggregate.
    /// </summary>
    /// <param name="record">The storage record to map.</param>
    /// <returns>A fully populated <see cref="FeatureFlag"/>.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the record contains an unrecognised condition type.
    /// </exception>
    public static FeatureFlag ToDomain(FlagRecord record)
    {
        var flag = new FeatureFlag(
            new FlagKey(record.Key),
            ToFlagValue(record.DefaultValue),
            record.Description,
            record.IsEnabled);

        foreach (var ruleRecord in record.Rules.OrderBy(r => r.Priority))
        {
            var condition = ToCondition(ruleRecord.Condition);
            var rule = new TargetingRule(
                ruleRecord.Id,
                ruleRecord.Priority,
                condition,
                ToFlagValue(ruleRecord.ReturnValue),
                ruleRecord.Description);

            flag.AddRule(rule);
        }

        return flag;
    }

    /// <summary>
    /// Maps a <see cref="FeatureFlag"/> domain aggregate into a <see cref="FlagRecord"/> for storage.
    /// </summary>
    /// <param name="flag">The domain aggregate to map.</param>
    /// <returns>A serialisable <see cref="FlagRecord"/>.</returns>
    public static FlagRecord ToRecord(FeatureFlag flag) => new()
    {
        Key = flag.Key.Value,
        Description = flag.Description,
        DefaultValue = ToValueRecord(flag.DefaultValue),
        IsEnabled = flag.IsEnabled,
        Rules = flag.Rules.Select(ToRuleRecord).ToList()
    };

    private static FlagValue ToFlagValue(FlagValueRecord record) => record.Kind switch
    {
        FlagValueKind.Boolean => FlagValue.FromBool(bool.Parse(record.Value)),
        FlagValueKind.String  => FlagValue.FromString(record.Value),
        _                     => throw new InvalidOperationException(
                                     $"Unknown FlagValueKind '{record.Kind}'.")
    };

    private static FlagValueRecord ToValueRecord(FlagValue value) => new()
    {
        Kind  = value.Kind,
        Value = value.Kind switch
        {
            FlagValueKind.Boolean => value.AsBool().ToString().ToLowerInvariant(),
            FlagValueKind.String  => value.AsString(),
            _                     => throw new InvalidOperationException($"Unknown FlagValueKind '{value.Kind}'.")
        }
    };

    private static RuleCondition ToCondition(ConditionRecord record) => record.Type switch
    {
        AttributeConditionType =>
            new AttributeCondition(
                record.AttributeName!,
                record.Operator!.Value,
                record.Value!),

        PercentageRolloutConditionType =>
            new PercentageRolloutCondition(record.Percentage!.Value),

        _ => throw new InvalidOperationException(
                 $"Unknown condition type '{record.Type}' in flag configuration.")
    };

    private static RuleRecord ToRuleRecord(TargetingRule rule) => new()
    {
        Id          = rule.Id,
        Priority    = rule.Priority,
        Description = rule.Description,
        ReturnValue = ToValueRecord(rule.ReturnValue),
        Condition   = ToConditionRecord(rule.Condition)
    };

    private static ConditionRecord ToConditionRecord(RuleCondition condition) => condition switch
    {
        AttributeCondition ac => new ConditionRecord
        {
            Type          = AttributeConditionType,
            AttributeName = ac.AttributeName,
            Operator      = ac.Operator,
            Value         = ac.Value
        },
        PercentageRolloutCondition prc => new ConditionRecord
        {
            Type       = PercentageRolloutConditionType,
            Percentage = prc.Percentage
        },
        _ => throw new InvalidOperationException(
                 $"Cannot serialise unknown condition type '{condition.GetType().Name}'.")
    };
}
