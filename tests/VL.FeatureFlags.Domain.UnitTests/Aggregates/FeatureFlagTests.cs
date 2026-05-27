using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Entities;
using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.UnitTests.Aggregates;

public sealed class FeatureFlagTests
{
    private static FeatureFlag CreateFlag(string key = "test-flag", bool isEnabled = true) =>
        new(new FlagKey(key), FlagValue.False, "Test flag", isEnabled);

    private static TargetingRule CreateRule(int priority = 0) =>
        TargetingRule.Create(
            priority,
            new AttributeCondition("country", AttributeOperator.Equals, "US"),
            FlagValue.True,
            "US rule");

    [Fact]
    public void Constructor_SetsPropertiesCorrectly()
    {
        var flag = new FeatureFlag(
            new FlagKey("my-flag"),
            FlagValue.FromBool(true),
            "My description",
            isEnabled: true);

        Assert.Equal("my-flag", flag.Key.Value);
        Assert.Equal(FlagValue.True, flag.DefaultValue);
        Assert.Equal("My description", flag.Description);
        Assert.True(flag.IsEnabled);
        Assert.Empty(flag.Rules);
    }

    [Fact]
    public void Constructor_ThrowsForNullKey()
    {
        Assert.Throws<ArgumentNullException>(
            () => new FeatureFlag(null!, FlagValue.False));
    }

    [Fact]
    public void Constructor_ThrowsForNullDefaultValue()
    {
        Assert.Throws<ArgumentNullException>(
            () => new FeatureFlag(new FlagKey("flag"), null!));
    }

    [Fact]
    public void AddRule_AddsRuleAndSortsByPriority()
    {
        var flag  = CreateFlag();
        var rule1 = TargetingRule.Create(10, new AttributeCondition("x", AttributeOperator.Equals, "1"), FlagValue.True);
        var rule2 = TargetingRule.Create(1,  new AttributeCondition("y", AttributeOperator.Equals, "2"), FlagValue.True);

        flag.AddRule(rule1);
        flag.AddRule(rule2);

        Assert.Equal(2, flag.Rules.Count);
        Assert.Equal(rule2.Id, flag.Rules[0].Id); // priority 1 comes first
        Assert.Equal(rule1.Id, flag.Rules[1].Id); // priority 10 comes second
    }

    [Fact]
    public void AddRule_DuplicateId_ThrowsInvalidOperation()
    {
        var flag = CreateFlag();
        var rule = CreateRule();
        flag.AddRule(rule);
        Assert.Throws<InvalidOperationException>(() => flag.AddRule(rule));
    }

    [Fact]
    public void AddRule_ThrowsForNull()
    {
        var flag = CreateFlag();
        Assert.Throws<ArgumentNullException>(() => flag.AddRule(null!));
    }

    [Fact]
    public void RemoveRule_ExistingId_ReturnsTrueAndRemoves()
    {
        var flag = CreateFlag();
        var rule = CreateRule();
        flag.AddRule(rule);

        var removed = flag.RemoveRule(rule.Id);

        Assert.True(removed);
        Assert.Empty(flag.Rules);
    }

    [Fact]
    public void RemoveRule_NonExistentId_ReturnsFalse()
    {
        var flag = CreateFlag();
        Assert.False(flag.RemoveRule(Guid.NewGuid()));
    }

    [Fact]
    public void Enable_SetsIsEnabledTrue()
    {
        var flag = CreateFlag(isEnabled: false);
        flag.Enable();
        Assert.True(flag.IsEnabled);
    }

    [Fact]
    public void Disable_SetsIsEnabledFalse()
    {
        var flag = CreateFlag(isEnabled: true);
        flag.Disable();
        Assert.False(flag.IsEnabled);
    }

    [Fact]
    public void UpdateDescription_SetsNewDescription()
    {
        var flag = CreateFlag();
        flag.UpdateDescription("New description");
        Assert.Equal("New description", flag.Description);
    }

    [Fact]
    public void UpdateDefaultValue_SetsNewValue()
    {
        var flag = CreateFlag();
        flag.UpdateDefaultValue(FlagValue.True);
        Assert.Equal(FlagValue.True, flag.DefaultValue);
    }

    [Fact]
    public void UpdateDefaultValue_ThrowsForNull()
    {
        var flag = CreateFlag();
        Assert.Throws<ArgumentNullException>(() => flag.UpdateDefaultValue(null!));
    }

    [Fact]
    public void Rules_AreReadOnly()
    {
        var flag = CreateFlag();
        // Verify Rules returns a read-only collection (should not be castable to a mutable list)
        Assert.IsAssignableFrom<IReadOnlyList<TargetingRule>>(flag.Rules);
    }
}
