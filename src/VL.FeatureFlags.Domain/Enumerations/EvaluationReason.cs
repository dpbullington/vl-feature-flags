namespace VL.FeatureFlags.Domain.Enumerations;

/// <summary>
/// Describes why a particular value was returned during flag evaluation.
/// Enables callers to distinguish default values from actively targeted results.
/// </summary>
public enum EvaluationReason
{
    /// <summary>
    /// The flag returned its configured default value because no targeting rule matched.
    /// </summary>
    Default,

    /// <summary>
    /// A targeting rule matched the user context, and the rule's configured value was returned.
    /// </summary>
    TargetingRuleMatch,

    /// <summary>
    /// The user fell within the percentage rollout bucket, and the rollout value was returned.
    /// </summary>
    PercentageRollout,

    /// <summary>
    /// The flag key was not found in the repository. A safe default was returned.
    /// </summary>
    FlagNotFound,

    /// <summary>
    /// The flag exists but is disabled; the default value was returned regardless of rules.
    /// </summary>
    FlagDisabled,
}
