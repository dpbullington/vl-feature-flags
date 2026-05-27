using VL.FeatureFlags.Domain.Abstractions;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Application.UnitTests.TestDoubles;

/// <summary>
/// Configurable test double for <see cref="VL.FeatureFlags.Domain.Interfaces.IFeatureFlagEvaluator"/>.
/// Returns the flag's default value by default; callers can override by setting <see cref="ResultOverride"/>.
/// </summary>
internal sealed class FakeFeatureFlagEvaluator : FeatureFlagEvaluatorBase
{
    /// <summary>
    /// When set, every call to <see cref="EvaluateAsync"/> returns this result.
    /// When <see langword="null"/>, the base-class logic returns the flag's default value.
    /// </summary>
    public EvaluationResult? ResultOverride { get; set; }

    protected override Task<EvaluationResult?> EvaluateRulesAsync(
        FeatureFlag flag,
        UserContext context,
        CancellationToken cancellationToken) =>
        Task.FromResult(ResultOverride);
}
