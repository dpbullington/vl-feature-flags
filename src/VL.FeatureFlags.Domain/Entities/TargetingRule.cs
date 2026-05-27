using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.Entities;

/// <summary>
/// Represents a single targeting rule within a <see cref="Aggregates.FeatureFlag"/>.
/// A rule pairs a <see cref="RuleCondition"/> (the <em>when</em>) with a
/// <see cref="FlagValue"/> (the <em>return</em>).
/// Rules are evaluated in ascending <see cref="Priority"/> order; the first match wins.
/// </summary>
public sealed class TargetingRule : IEquatable<TargetingRule>
{
    /// <summary>
    /// Gets the unique identifier of this rule within the flag's rule collection.
    /// Assigned by the owning <see cref="Aggregates.FeatureFlag"/> aggregate.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Gets the evaluation priority. Lower values are evaluated first.
    /// Must be a non-negative integer.
    /// </summary>
    public int Priority { get; }

    /// <summary>
    /// Gets an optional human-readable description of this rule's intent,
    /// used in <see cref="ValueObjects.EvaluationResult.RuleDescription"/>.
    /// </summary>
    public string? Description { get; }

    /// <summary>
    /// Gets the condition that must be satisfied for this rule to match.
    /// </summary>
    public RuleCondition Condition { get; }

    /// <summary>
    /// Gets the value to return when this rule's <see cref="Condition"/> matches.
    /// </summary>
    public FlagValue ReturnValue { get; }

    /// <summary>
    /// Initialises a new <see cref="TargetingRule"/>.
    /// </summary>
    /// <param name="id">The rule's unique identifier.</param>
    /// <param name="priority">Evaluation priority (lower = first). Must be ≥ 0.</param>
    /// <param name="condition">The matching condition.</param>
    /// <param name="returnValue">The value to return on match.</param>
    /// <param name="description">Optional human-readable description.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="condition"/> or <paramref name="returnValue"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="priority"/> is negative.
    /// </exception>
    public TargetingRule(
        Guid id,
        int priority,
        RuleCondition condition,
        FlagValue returnValue,
        string? description = null)
    {
        ArgumentNullException.ThrowIfNull(condition, nameof(condition));
        ArgumentNullException.ThrowIfNull(returnValue, nameof(returnValue));
        if (priority < 0)
            throw new ArgumentOutOfRangeException(
                nameof(priority), priority, "Priority must be a non-negative integer.");

        Id = id;
        Priority = priority;
        Condition = condition;
        ReturnValue = returnValue;
        Description = description;
    }

    /// <summary>
    /// Convenience factory that auto-generates a new <see cref="Guid"/> for the rule ID.
    /// </summary>
    /// <param name="priority">Evaluation priority (lower = first). Must be ≥ 0.</param>
    /// <param name="condition">The matching condition.</param>
    /// <param name="returnValue">The value to return on match.</param>
    /// <param name="description">Optional human-readable description.</param>
    /// <returns>A new <see cref="TargetingRule"/> with a generated ID.</returns>
    public static TargetingRule Create(
        int priority,
        RuleCondition condition,
        FlagValue returnValue,
        string? description = null) =>
        new(Guid.NewGuid(), priority, condition, returnValue, description);

    /// <inheritdoc />
    public bool Equals(TargetingRule? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id == other.Id;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is TargetingRule other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => Id.GetHashCode();

    /// <summary>Equality operator.</summary>
    public static bool operator ==(TargetingRule? left, TargetingRule? right) =>
        left?.Equals(right) ?? right is null;

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(TargetingRule? left, TargetingRule? right) => !(left == right);
}
