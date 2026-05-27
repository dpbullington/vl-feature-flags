using System.Text.Json.Serialization;
using VL.FeatureFlags.Domain.Enumerations;

namespace VL.FeatureFlags.Infrastructure.Serialization;

/// <summary>
/// Root storage model representing the entire feature-flag configuration file.
/// Deserialised from and serialised to JSON by <c>JsonFileFeatureFlagRepository</c>.
/// </summary>
internal sealed class FlagStore
{
    /// <summary>Gets or sets the collection of persisted flag records.</summary>
    [JsonPropertyName("flags")]
    public List<FlagRecord> Flags { get; set; } = [];
}

/// <summary>
/// Serialisation record for a single <see cref="Domain.Aggregates.FeatureFlag"/>.
/// </summary>
internal sealed class FlagRecord
{
    /// <summary>Gets or sets the normalised flag key.</summary>
    [JsonPropertyName("key")]
    public string Key { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional description.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>Gets or sets the default value record.</summary>
    [JsonPropertyName("defaultValue")]
    public FlagValueRecord DefaultValue { get; set; } = new();

    /// <summary>Gets or sets whether the flag is active.</summary>
    [JsonPropertyName("isEnabled")]
    public bool IsEnabled { get; set; } = true;

    /// <summary>Gets or sets the targeting rules.</summary>
    [JsonPropertyName("rules")]
    public List<RuleRecord> Rules { get; set; } = [];
}

/// <summary>
/// Serialisation record for a <see cref="Domain.ValueObjects.FlagValue"/>.
/// </summary>
internal sealed class FlagValueRecord
{
    /// <summary>Gets or sets the value kind discriminator.</summary>
    [JsonPropertyName("kind")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public FlagValueKind Kind { get; set; }

    /// <summary>
    /// Gets or sets the raw value as a <see cref="string"/>.
    /// Booleans are stored as <c>"true"</c> / <c>"false"</c>.
    /// </summary>
    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;
}

/// <summary>
/// Serialisation record for a <see cref="Domain.Entities.TargetingRule"/>.
/// </summary>
internal sealed class RuleRecord
{
    /// <summary>Gets or sets the rule's unique identifier.</summary>
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    /// <summary>Gets or sets the rule's evaluation priority.</summary>
    [JsonPropertyName("priority")]
    public int Priority { get; set; }

    /// <summary>Gets or sets the optional description.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>Gets or sets the condition record.</summary>
    [JsonPropertyName("condition")]
    public ConditionRecord Condition { get; set; } = new();

    /// <summary>Gets or sets the value to return on match.</summary>
    [JsonPropertyName("returnValue")]
    public FlagValueRecord ReturnValue { get; set; } = new();
}

/// <summary>
/// Serialisation record for a <see cref="Domain.ValueObjects.RuleCondition"/>.
/// Uses a <c>type</c> discriminator to distinguish condition variants.
/// </summary>
internal sealed class ConditionRecord
{
    /// <summary>
    /// Gets or sets the condition type discriminator.
    /// Valid values: <c>"AttributeCondition"</c>, <c>"PercentageRolloutCondition"</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    // AttributeCondition fields

    /// <summary>Gets or sets the attribute name (used when <see cref="Type"/> is <c>"AttributeCondition"</c>).</summary>
    [JsonPropertyName("attributeName")]
    public string? AttributeName { get; set; }

    /// <summary>Gets or sets the attribute operator (used when <see cref="Type"/> is <c>"AttributeCondition"</c>).</summary>
    [JsonPropertyName("operator")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public AttributeOperator? Operator { get; set; }

    /// <summary>Gets or sets the comparison value (used when <see cref="Type"/> is <c>"AttributeCondition"</c>).</summary>
    [JsonPropertyName("value")]
    public string? Value { get; set; }

    // PercentageRolloutCondition fields

    /// <summary>Gets or sets the rollout percentage (used when <see cref="Type"/> is <c>"PercentageRolloutCondition"</c>).</summary>
    [JsonPropertyName("percentage")]
    public double? Percentage { get; set; }
}
