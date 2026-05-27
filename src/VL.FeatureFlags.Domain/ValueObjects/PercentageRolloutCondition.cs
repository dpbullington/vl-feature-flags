namespace VL.FeatureFlags.Domain.ValueObjects;

/// <summary>
/// A targeting-rule condition that matches a deterministic, stable percentage of users
/// based on a hash of the user ID and flag key.
/// <para>
/// Stability guarantee: given the same <c>UserId</c> and flag key, the hash bucket
/// is identical across process restarts, machines, and languages — provided the flag
/// configuration itself is unchanged.
/// </para>
/// <para>
/// When the <see cref="UserContext"/> has no <c>UserId</c>, the condition evaluates to
/// <see langword="false"/> so that anonymous users never receive partial-rollout values
/// non-deterministically.
/// </para>
/// </summary>
public sealed class PercentageRolloutCondition : RuleCondition
{
    private const double MinPercentage = 0.0;
    private const double MaxPercentage = 100.0;

    /// <summary>
    /// Gets the percentage of users (0–100 inclusive) that should receive the rollout value.
    /// </summary>
    public double Percentage { get; }

    /// <summary>
    /// Initialises a new <see cref="PercentageRolloutCondition"/>.
    /// </summary>
    /// <param name="percentage">
    /// The rollout percentage in the range [0, 100].
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="percentage"/> is less than 0 or greater than 100.
    /// </exception>
    public PercentageRolloutCondition(double percentage)
    {
        if (percentage is < MinPercentage or > MaxPercentage)
            throw new ArgumentOutOfRangeException(
                nameof(percentage),
                percentage,
                $"Percentage must be in the range [{MinPercentage}, {MaxPercentage}].");

        Percentage = percentage;
    }

    /// <inheritdoc />
    public override bool Equals(RuleCondition? other) =>
        other is PercentageRolloutCondition prc &&
        Math.Abs(Percentage - prc.Percentage) < double.Epsilon;

    /// <inheritdoc />
    public override int GetHashCode() => Percentage.GetHashCode();

    /// <summary>Returns a diagnostic string, e.g. <c>Percentage(25%)</c>.</summary>
    public override string ToString() => $"Percentage({Percentage}%)";
}
