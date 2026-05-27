namespace VL.FeatureFlags.Domain.ValueObjects;

/// <summary>
/// Abstract base class for all targeting-rule condition data objects.
/// A condition is a pure-data value object that describes <em>what</em> to match;
/// the actual matching logic lives in the infrastructure-layer evaluators
/// (<c>IRuleConditionEvaluator</c>), keeping the domain free of evaluation policy.
/// </summary>
public abstract class RuleCondition : IEquatable<RuleCondition>
{
    /// <summary>
    /// When overridden in a derived class, determines whether this condition
    /// is semantically equal to <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The condition to compare with.</param>
    /// <returns>
    /// <see langword="true"/> if the two conditions represent the same matching criteria;
    /// otherwise <see langword="false"/>.
    /// </returns>
    public abstract bool Equals(RuleCondition? other);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is RuleCondition other && Equals(other);

    /// <inheritdoc />
    public abstract override int GetHashCode();

    /// <summary>Equality operator.</summary>
    public static bool operator ==(RuleCondition? left, RuleCondition? right) =>
        left?.Equals(right) ?? right is null;

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(RuleCondition? left, RuleCondition? right) => !(left == right);
}
