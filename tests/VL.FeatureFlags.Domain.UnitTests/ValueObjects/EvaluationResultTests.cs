using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.UnitTests.ValueObjects;

public sealed class EvaluationResultTests
{
    private static readonly FlagKey Key = new("my-flag");

    [Fact]
    public void NotFound_ReturnsCorrectReasonAndFalseDefault()
    {
        var result = EvaluationResult.NotFound(Key);
        Assert.Equal(EvaluationReason.FlagNotFound, result.Reason);
        Assert.Equal(FlagValue.False, result.Value);
        Assert.Null(result.RuleDescription);
    }

    [Fact]
    public void Default_ReturnsCorrectReasonAndValue()
    {
        var result = EvaluationResult.Default(Key, FlagValue.True);
        Assert.Equal(EvaluationReason.Default, result.Reason);
        Assert.Equal(FlagValue.True, result.Value);
    }

    [Fact]
    public void Disabled_ReturnsCorrectReason()
    {
        var result = EvaluationResult.Disabled(Key, FlagValue.False);
        Assert.Equal(EvaluationReason.FlagDisabled, result.Reason);
    }

    [Fact]
    public void Constructor_ThrowsForNullFlagKey()
    {
        Assert.Throws<ArgumentNullException>(
            () => new EvaluationResult(null!, FlagValue.True, EvaluationReason.Default));
    }

    [Fact]
    public void Constructor_ThrowsForNullValue()
    {
        Assert.Throws<ArgumentNullException>(
            () => new EvaluationResult(Key, null!, EvaluationReason.Default));
    }

    [Fact]
    public void Equality_SameProperties_IsEqual()
    {
        var a = new EvaluationResult(Key, FlagValue.True, EvaluationReason.TargetingRuleMatch, "US rule");
        var b = new EvaluationResult(Key, FlagValue.True, EvaluationReason.TargetingRuleMatch, "US rule");
        Assert.Equal(a, b);
        Assert.True(a == b);
    }

    [Fact]
    public void Equality_DifferentReason_IsNotEqual()
    {
        var a = EvaluationResult.Default(Key, FlagValue.False);
        var b = EvaluationResult.NotFound(Key);
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void ToString_ContainsFlagKeyAndReason()
    {
        var result = EvaluationResult.Default(Key, FlagValue.True);
        var str = result.ToString();
        Assert.Contains("my-flag", str);
        Assert.Contains("Default", str);
    }
}
