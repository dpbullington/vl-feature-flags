using VL.FeatureFlags.Domain.Interfaces;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.Abstractions;

/// <summary>
/// Provides a base implementation of <see cref="IRuleConditionEvaluator"/> that guards
/// <see cref="Evaluate"/> against condition types not handled by this evaluator.
/// Concrete evaluators implement <see cref="CanEvaluate"/> and <see cref="EvaluateCore"/>.
/// </summary>
public abstract class RuleConditionEvaluatorBase : IRuleConditionEvaluator
{
    /// <inheritdoc />
    public abstract bool CanEvaluate(RuleCondition condition);

    /// <summary>
    /// Validates that this evaluator can handle <paramref name="condition"/>, then delegates to
    /// <see cref="EvaluateCore"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown when <see cref="CanEvaluate"/> returns <see langword="false"/> for the given condition.
    /// </exception>
    /// <inheritdoc />
    public bool Evaluate(RuleCondition condition, UserContext context, FlagKey flagKey)
    {
        if (!CanEvaluate(condition))
            throw new InvalidOperationException(
                $"{GetType().Name} cannot evaluate a condition of type '{condition.GetType().Name}'.");

        return EvaluateCore(condition, context, flagKey);
    }

    /// <summary>
    /// When overridden in a derived class, performs the actual condition evaluation.
    /// Called only after <see cref="CanEvaluate"/> has returned <see langword="true"/>.
    /// </summary>
    /// <param name="condition">The condition to evaluate.</param>
    /// <param name="context">The user context.</param>
    /// <param name="flagKey">The key of the flag being evaluated.</param>
    /// <returns>
    /// <see langword="true"/> if the condition is satisfied; <see langword="false"/> otherwise.
    /// </returns>
    protected abstract bool EvaluateCore(
        RuleCondition condition,
        UserContext context,
        FlagKey flagKey);
}
