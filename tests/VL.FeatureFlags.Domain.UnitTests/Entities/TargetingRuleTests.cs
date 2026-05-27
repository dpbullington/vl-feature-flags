using VL.FeatureFlags.Domain.Entities;
using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.UnitTests.Entities;

public sealed class TargetingRuleTests
{
    private static readonly RuleCondition AnyCondition =
        new AttributeCondition("country", AttributeOperator.Equals, "US");

    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var id = Guid.NewGuid();
        var rule = new TargetingRule(id, 1, AnyCondition, FlagValue.True, "US users");

        Assert.Equal(id, rule.Id);
        Assert.Equal(1, rule.Priority);
        Assert.Equal(AnyCondition, rule.Condition);
        Assert.Equal(FlagValue.True, rule.ReturnValue);
        Assert.Equal("US users", rule.Description);
    }

    [Fact]
    public void Constructor_ThrowsForNullCondition()
    {
        Assert.Throws<ArgumentNullException>(
            () => new TargetingRule(Guid.NewGuid(), 0, null!, FlagValue.True));
    }

    [Fact]
    public void Constructor_ThrowsForNullReturnValue()
    {
        Assert.Throws<ArgumentNullException>(
            () => new TargetingRule(Guid.NewGuid(), 0, AnyCondition, null!));
    }

    [Fact]
    public void Constructor_ThrowsForNegativePriority()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new TargetingRule(Guid.NewGuid(), -1, AnyCondition, FlagValue.True));
    }

    [Fact]
    public void Create_GeneratesUniqueId()
    {
        var rule1 = TargetingRule.Create(0, AnyCondition, FlagValue.True);
        var rule2 = TargetingRule.Create(0, AnyCondition, FlagValue.True);
        Assert.NotEqual(rule1.Id, rule2.Id);
    }

    [Fact]
    public void Equality_SameId_IsEqual()
    {
        var id = Guid.NewGuid();
        var a = new TargetingRule(id, 1, AnyCondition, FlagValue.True);
        var b = new TargetingRule(id, 2, AnyCondition, FlagValue.False); // different priority/value
        Assert.Equal(a, b); // equality is ID-based
    }

    [Fact]
    public void Equality_DifferentId_IsNotEqual()
    {
        var a = TargetingRule.Create(0, AnyCondition, FlagValue.True);
        var b = TargetingRule.Create(0, AnyCondition, FlagValue.True);
        Assert.NotEqual(a, b);
    }
}
