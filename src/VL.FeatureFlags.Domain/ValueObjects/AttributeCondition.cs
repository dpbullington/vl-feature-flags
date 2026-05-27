using VL.FeatureFlags.Domain.Enumerations;

namespace VL.FeatureFlags.Domain.ValueObjects;

/// <summary>
/// A targeting-rule condition that matches users by comparing a named attribute
/// value against a configured string using a specified <see cref="AttributeOperator"/>.
/// <example>
/// <code>
/// var condition = new AttributeCondition("country", AttributeOperator.Equals, "US");
/// </code>
/// </example>
/// </summary>
public sealed class AttributeCondition : RuleCondition
{
    /// <summary>Gets the name of the user attribute to inspect (case-insensitive).</summary>
    public string AttributeName { get; }

    /// <summary>Gets the comparison operator to apply.</summary>
    public AttributeOperator Operator { get; }

    /// <summary>Gets the value to compare the user attribute against.</summary>
    public string Value { get; }

    /// <summary>
    /// Initialises a new <see cref="AttributeCondition"/>.
    /// </summary>
    /// <param name="attributeName">The attribute name to match. Must be non-null and non-whitespace.</param>
    /// <param name="operator">The comparison operator.</param>
    /// <param name="value">The value to compare against. Must not be <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="attributeName"/> is <see langword="null"/> or whitespace.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public AttributeCondition(string attributeName, AttributeOperator @operator, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeName, nameof(attributeName));
        ArgumentNullException.ThrowIfNull(value, nameof(value));
        AttributeName = attributeName.Trim().ToLowerInvariant();
        Operator = @operator;
        Value = value;
    }

    /// <inheritdoc />
    public override bool Equals(RuleCondition? other)
    {
        if (other is not AttributeCondition ac) return false;
        return string.Equals(AttributeName, ac.AttributeName, StringComparison.Ordinal)
            && Operator == ac.Operator
            && string.Equals(Value, ac.Value, StringComparison.Ordinal);
    }

    /// <inheritdoc />
    public override int GetHashCode() =>
        HashCode.Combine(AttributeName, Operator, Value);

    /// <summary>Returns a diagnostic string, e.g. <c>country Equals "US"</c>.</summary>
    public override string ToString() => $"{AttributeName} {Operator} \"{Value}\"";
}
