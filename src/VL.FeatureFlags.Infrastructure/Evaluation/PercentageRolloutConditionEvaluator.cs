using VL.FeatureFlags.Domain.Abstractions;
using VL.FeatureFlags.Domain.Interfaces;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Infrastructure.Evaluation;

/// <summary>
/// Evaluates <see cref="PercentageRolloutCondition"/> targeting rules by hashing the user's
/// stable ID and the flag key to derive a bucket in [0, 99], then comparing the bucket against
/// the configured percentage.
/// <para>
/// When the user context has no <c>UserId</c>, the evaluator always returns
/// <see langword="false"/> so anonymous users never receive partial-rollout values
/// non-deterministically.
/// </para>
/// </summary>
public sealed class PercentageRolloutConditionEvaluator : RuleConditionEvaluatorBase
{
    private readonly IHashProvider _hashProvider;

    /// <summary>
    /// Initialises the evaluator with the given <paramref name="hashProvider"/>.
    /// </summary>
    /// <param name="hashProvider">Provides stable bucket derivation for user/flag pairs.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="hashProvider"/> is <see langword="null"/>.
    /// </exception>
    public PercentageRolloutConditionEvaluator(IHashProvider hashProvider)
    {
        ArgumentNullException.ThrowIfNull(hashProvider, nameof(hashProvider));
        _hashProvider = hashProvider;
    }

    /// <summary>
    /// Returns <see langword="true"/> only for <see cref="PercentageRolloutCondition"/> instances.
    /// </summary>
    /// <inheritdoc />
    public override bool CanEvaluate(RuleCondition condition) =>
        condition is PercentageRolloutCondition;

    /// <summary>
    /// Computes the user's bucket via the hash provider and returns <see langword="true"/>
    /// if the bucket falls within the configured percentage.
    /// </summary>
    /// <inheritdoc />
    protected override bool EvaluateCore(
        RuleCondition condition,
        UserContext context,
        FlagKey flagKey)
    {
        var prc = (PercentageRolloutCondition)condition;

        if (context.UserId is null)
            return false;

        var bucket = _hashProvider.ComputeBucket(context.UserId, flagKey.Value);
        return bucket < prc.Percentage;
    }
}
