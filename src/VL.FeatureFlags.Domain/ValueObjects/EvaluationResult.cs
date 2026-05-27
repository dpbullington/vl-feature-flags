using VL.FeatureFlags.Domain.Enumerations;

namespace VL.FeatureFlags.Domain.ValueObjects;

/// <summary>
/// Encapsulates the outcome of a single feature-flag evaluation, including the resolved value
/// and the reason that value was chosen. Immutable.
/// </summary>
public sealed class EvaluationResult : IEquatable<EvaluationResult>
{
    /// <summary>Gets the key of the flag that was evaluated.</summary>
    public FlagKey FlagKey { get; }

    /// <summary>Gets the resolved value for the evaluated flag and user context.</summary>
    public FlagValue Value { get; }

    /// <summary>
    /// Gets the reason the resolved <see cref="Value"/> was chosen,
    /// enabling callers to distinguish defaults from actively targeted results.
    /// </summary>
    public EvaluationReason Reason { get; }

    /// <summary>
    /// Gets the human-readable description of the matching rule, if any.
    /// <see langword="null"/> when <see cref="Reason"/> is <see cref="EvaluationReason.Default"/>,
    /// <see cref="EvaluationReason.FlagNotFound"/>, or <see cref="EvaluationReason.FlagDisabled"/>.
    /// </summary>
    public string? RuleDescription { get; }

    /// <summary>
    /// Initialises a new <see cref="EvaluationResult"/>.
    /// </summary>
    /// <param name="flagKey">The evaluated flag key.</param>
    /// <param name="value">The resolved value.</param>
    /// <param name="reason">The reason for the resolved value.</param>
    /// <param name="ruleDescription">Optional description of the matched rule.</param>
    public EvaluationResult(
        FlagKey flagKey,
        FlagValue value,
        EvaluationReason reason,
        string? ruleDescription = null)
    {
        ArgumentNullException.ThrowIfNull(flagKey, nameof(flagKey));
        ArgumentNullException.ThrowIfNull(value, nameof(value));
        FlagKey = flagKey;
        Value = value;
        Reason = reason;
        RuleDescription = ruleDescription;
    }

    /// <summary>
    /// Creates a result representing a flag that was not found.
    /// Returns a safe Boolean <c>false</c> default.
    /// </summary>
    /// <param name="flagKey">The key that was looked up.</param>
    /// <returns>A <see cref="EvaluationResult"/> with reason <see cref="EvaluationReason.FlagNotFound"/>.</returns>
    public static EvaluationResult NotFound(FlagKey flagKey) =>
        new(flagKey, FlagValue.False, EvaluationReason.FlagNotFound);

    /// <summary>
    /// Creates a result for a flag that matched no rules and returned its default value.
    /// </summary>
    /// <param name="flagKey">The evaluated flag key.</param>
    /// <param name="defaultValue">The flag's configured default value.</param>
    /// <returns>A <see cref="EvaluationResult"/> with reason <see cref="EvaluationReason.Default"/>.</returns>
    public static EvaluationResult Default(FlagKey flagKey, FlagValue defaultValue) =>
        new(flagKey, defaultValue, EvaluationReason.Default);

    /// <summary>
    /// Creates a result for a disabled flag returning its default value.
    /// </summary>
    /// <param name="flagKey">The evaluated flag key.</param>
    /// <param name="defaultValue">The flag's configured default value.</param>
    /// <returns>A <see cref="EvaluationResult"/> with reason <see cref="EvaluationReason.FlagDisabled"/>.</returns>
    public static EvaluationResult Disabled(FlagKey flagKey, FlagValue defaultValue) =>
        new(flagKey, defaultValue, EvaluationReason.FlagDisabled);

    /// <inheritdoc />
    public bool Equals(EvaluationResult? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return FlagKey == other.FlagKey
            && Value == other.Value
            && Reason == other.Reason
            && RuleDescription == other.RuleDescription;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is EvaluationResult other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() =>
        HashCode.Combine(FlagKey, Value, Reason, RuleDescription);

    /// <summary>Returns a diagnostic string, e.g. <c>dark-mode → Boolean(true) [TargetingRuleMatch]</c>.</summary>
    public override string ToString() =>
        $"{FlagKey} → {Value} [{Reason}]" +
        (RuleDescription is not null ? $" ({RuleDescription})" : string.Empty);

    /// <summary>Equality operator.</summary>
    public static bool operator ==(EvaluationResult? left, EvaluationResult? right) =>
        left?.Equals(right) ?? right is null;

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(EvaluationResult? left, EvaluationResult? right) => !(left == right);
}
