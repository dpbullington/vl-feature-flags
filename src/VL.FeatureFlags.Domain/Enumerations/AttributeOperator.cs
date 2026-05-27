namespace VL.FeatureFlags.Domain.Enumerations;

/// <summary>
/// Defines the comparison operators available for attribute-based targeting rule conditions.
/// </summary>
public enum AttributeOperator
{
    /// <summary>
    /// The attribute value exactly matches the condition value (case-insensitive).
    /// </summary>
    Equals,

    /// <summary>
    /// The attribute value does not match the condition value (case-insensitive).
    /// </summary>
    NotEquals,

    /// <summary>
    /// The attribute value contains the condition value as a substring (case-insensitive).
    /// </summary>
    Contains,

    /// <summary>
    /// The attribute value starts with the condition value (case-insensitive).
    /// </summary>
    StartsWith,

    /// <summary>
    /// The attribute value ends with the condition value (case-insensitive).
    /// </summary>
    EndsWith,

    /// <summary>
    /// The attribute value is one of a comma-separated list of values (case-insensitive).
    /// </summary>
    In,
}
