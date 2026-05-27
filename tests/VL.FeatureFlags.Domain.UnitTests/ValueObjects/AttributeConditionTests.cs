using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.UnitTests.ValueObjects;

public sealed class AttributeConditionTests
{
    [Fact]
    public void Constructor_NormalisesAttributeNameToLowercase()
    {
        var cond = new AttributeCondition("Country", AttributeOperator.Equals, "US");
        Assert.Equal("country", cond.AttributeName);
    }

    [Fact]
    public void Constructor_ThrowsForNullAttributeName()
    {
        Assert.Throws<ArgumentNullException>(
            () => new AttributeCondition(null!, AttributeOperator.Equals, "US"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_ThrowsForEmptyOrWhitespaceAttributeName(string name)
    {
        Assert.Throws<ArgumentException>(
            () => new AttributeCondition(name, AttributeOperator.Equals, "US"));
    }

    [Fact]
    public void Constructor_ThrowsForNullValue()
    {
        Assert.Throws<ArgumentNullException>(
            () => new AttributeCondition("country", AttributeOperator.Equals, null!));
    }

    [Fact]
    public void Equality_SameData_IsEqual()
    {
        var a = new AttributeCondition("country", AttributeOperator.Equals, "US");
        var b = new AttributeCondition("Country", AttributeOperator.Equals, "US");
        Assert.Equal(a, b);
    }

    [Fact]
    public void Equality_DifferentOperator_IsNotEqual()
    {
        var a = new AttributeCondition("country", AttributeOperator.Equals,    "US");
        var b = new AttributeCondition("country", AttributeOperator.NotEquals, "US");
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void ToString_ContainsKeyParts()
    {
        var cond = new AttributeCondition("country", AttributeOperator.Equals, "US");
        var str = cond.ToString();
        Assert.Contains("country", str);
        Assert.Contains("Equals", str);
        Assert.Contains("US", str);
    }
}
