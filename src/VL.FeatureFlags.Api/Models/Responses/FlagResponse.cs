namespace VL.FeatureFlags.Api.Models.Responses;

/// <summary>
/// Response body representing a feature flag's configuration.
/// </summary>
public sealed class FlagResponse
{
    /// <summary>Gets or sets the normalised flag key.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the flag's default Boolean value.</summary>
    public bool DefaultValue { get; set; }

    /// <summary>Gets or sets whether the flag is currently active.</summary>
    public bool IsEnabled { get; set; }

    /// <summary>Gets or sets the targeting rules attached to this flag.</summary>
    public List<RuleResponse> Rules { get; set; } = [];
}

/// <summary>
/// Response body representing a single targeting rule.
/// </summary>
public sealed class RuleResponse
{
    /// <summary>Gets or sets the rule's unique identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the evaluation priority.</summary>
    public int Priority { get; set; }

    /// <summary>Gets or sets the optional description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the Boolean value returned when this rule matches.</summary>
    public bool ReturnValue { get; set; }

    /// <summary>Gets or sets the condition type descriptor.</summary>
    public string ConditionType { get; set; } = string.Empty;

    /// <summary>Gets or sets condition-specific details for display.</summary>
    public Dictionary<string, string?> ConditionDetails { get; set; } = [];
}
