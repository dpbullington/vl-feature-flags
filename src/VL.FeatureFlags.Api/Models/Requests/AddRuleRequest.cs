using System.ComponentModel.DataAnnotations;
using VL.FeatureFlags.Domain.Enumerations;

namespace VL.FeatureFlags.Api.Models.Requests;

/// <summary>
/// Request body for adding a targeting rule to an existing feature flag.
/// </summary>
public sealed class AddRuleRequest
{
    /// <summary>
    /// Gets or sets the evaluation priority (lower values evaluated first). Must be ≥ 0.
    /// </summary>
    [Range(0, int.MaxValue)]
    public int Priority { get; set; }

    /// <summary>Gets or sets an optional description of the rule's intent.</summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the Boolean value returned when this rule's condition matches.
    /// </summary>
    public bool ReturnValue { get; set; }

    /// <summary>
    /// Gets or sets the condition type discriminator.
    /// Valid values: <c>"attribute"</c>, <c>"percentage"</c>.
    /// </summary>
    [Required]
    public string ConditionType { get; set; } = string.Empty;

    // ── Attribute condition fields ───────────────────────────────────────────

    /// <summary>
    /// Gets or sets the attribute name.
    /// Required when <see cref="ConditionType"/> is <c>"attribute"</c>.
    /// </summary>
    public string? AttributeName { get; set; }

    /// <summary>
    /// Gets or sets the attribute comparison operator.
    /// Required when <see cref="ConditionType"/> is <c>"attribute"</c>.
    /// </summary>
    public AttributeOperator? Operator { get; set; }

    /// <summary>
    /// Gets or sets the value to compare the attribute against.
    /// Required when <see cref="ConditionType"/> is <c>"attribute"</c>.
    /// </summary>
    public string? AttributeValue { get; set; }

    // ── Percentage rollout fields ────────────────────────────────────────────

    /// <summary>
    /// Gets or sets the rollout percentage in the range [0, 100].
    /// Required when <see cref="ConditionType"/> is <c>"percentage"</c>.
    /// </summary>
    [Range(0.0, 100.0)]
    public double? Percentage { get; set; }
}
