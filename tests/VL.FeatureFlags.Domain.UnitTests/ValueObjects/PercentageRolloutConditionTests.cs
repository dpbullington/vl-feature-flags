using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.UnitTests.ValueObjects;

public sealed class PercentageRolloutConditionTests
{
    [Theory]
    [InlineData(0.0)]
    [InlineData(50.0)]
    [InlineData(100.0)]
    public void Constructor_ValidPercentage_Succeeds(double percentage)
    {
        var cond = new PercentageRolloutCondition(percentage);
        Assert.Equal(percentage, cond.Percentage);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    [InlineData(-100)]
    public void Constructor_OutOfRangePercentage_Throws(double percentage)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new PercentageRolloutCondition(percentage));
    }

    [Fact]
    public void Equality_SamePercentage_IsEqual()
    {
        var a = new PercentageRolloutCondition(25.0);
        var b = new PercentageRolloutCondition(25.0);
        Assert.Equal(a, b);
    }

    [Fact]
    public void Equality_DifferentPercentage_IsNotEqual()
    {
        var a = new PercentageRolloutCondition(25.0);
        var b = new PercentageRolloutCondition(50.0);
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void ToString_ContainsPercentage()
    {
        var cond = new PercentageRolloutCondition(25.0);
        Assert.Contains("25", cond.ToString());
    }
}
