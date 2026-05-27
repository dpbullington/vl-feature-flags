using VL.FeatureFlags.Domain.Entities;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.Aggregates;

/// <summary>
/// The primary aggregate root of the domain. Represents a single feature flag,
/// its configuration, and the ordered list of targeting rules that govern evaluation.
/// <para>
/// All mutation is performed through explicit domain methods to preserve invariants:
/// rules remain sorted by priority, and duplicate rule IDs are rejected.
/// </para>
/// </summary>
public sealed class FeatureFlag
{
    private readonly List<TargetingRule> _rules = [];

    /// <summary>Gets the unique key identifying this flag.</summary>
    public FlagKey Key { get; }

    /// <summary>Gets an optional human-readable description of the flag's purpose.</summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the default value returned when no targeting rule matches,
    /// or when the flag is disabled.
    /// </summary>
    public FlagValue DefaultValue { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this flag is active.
    /// When <see langword="false"/>, evaluation always returns <see cref="DefaultValue"/>
    /// regardless of targeting rules.
    /// </summary>
    public bool IsEnabled { get; private set; }

    /// <summary>
    /// Gets the targeting rules in ascending priority order (lowest priority value first).
    /// The first matching rule during evaluation wins.
    /// </summary>
    public IReadOnlyList<TargetingRule> Rules => _rules.AsReadOnly();

    /// <summary>
    /// Initialises a new <see cref="FeatureFlag"/> aggregate.
    /// </summary>
    /// <param name="key">The unique flag key.</param>
    /// <param name="defaultValue">The value returned when no rule matches.</param>
    /// <param name="description">Optional human-readable purpose statement.</param>
    /// <param name="isEnabled">Whether the flag is active (defaults to <see langword="true"/>).</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="key"/> or <paramref name="defaultValue"/> is <see langword="null"/>.
    /// </exception>
    public FeatureFlag(
        FlagKey key,
        FlagValue defaultValue,
        string? description = null,
        bool isEnabled = true)
    {
        ArgumentNullException.ThrowIfNull(key, nameof(key));
        ArgumentNullException.ThrowIfNull(defaultValue, nameof(defaultValue));
        Key = key;
        DefaultValue = defaultValue;
        Description = description;
        IsEnabled = isEnabled;
    }

    /// <summary>
    /// Adds a targeting rule to this flag. Rules with lower priority values
    /// are evaluated before rules with higher priority values.
    /// </summary>
    /// <param name="rule">The rule to add.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="rule"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when a rule with the same <see cref="TargetingRule.Id"/> already exists.
    /// </exception>
    public void AddRule(TargetingRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule, nameof(rule));
        if (_rules.Any(r => r.Id == rule.Id))
            throw new InvalidOperationException(
                $"A rule with id '{rule.Id}' already exists on flag '{Key}'.");

        _rules.Add(rule);
        _rules.Sort(static (a, b) => a.Priority.CompareTo(b.Priority));
    }

    /// <summary>
    /// Removes the targeting rule with the given <paramref name="ruleId"/>, if present.
    /// </summary>
    /// <param name="ruleId">The ID of the rule to remove.</param>
    /// <returns>
    /// <see langword="true"/> if the rule was found and removed; <see langword="false"/> otherwise.
    /// </returns>
    public bool RemoveRule(Guid ruleId)
    {
        var existing = _rules.FirstOrDefault(r => r.Id == ruleId);
        return existing is not null && _rules.Remove(existing);
    }

    /// <summary>Updates the flag's description.</summary>
    /// <param name="description">The new description, or <see langword="null"/> to clear it.</param>
    public void UpdateDescription(string? description) => Description = description;

    /// <summary>Updates the flag's default value.</summary>
    /// <param name="defaultValue">The new default value.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="defaultValue"/> is <see langword="null"/>.
    /// </exception>
    public void UpdateDefaultValue(FlagValue defaultValue)
    {
        ArgumentNullException.ThrowIfNull(defaultValue, nameof(defaultValue));
        DefaultValue = defaultValue;
    }

    /// <summary>Enables the flag so that targeting rules are evaluated during flag resolution.</summary>
    public void Enable() => IsEnabled = true;

    /// <summary>
    /// Disables the flag; all evaluations return <see cref="DefaultValue"/> regardless of targeting rules.
    /// </summary>
    public void Disable() => IsEnabled = false;
}
