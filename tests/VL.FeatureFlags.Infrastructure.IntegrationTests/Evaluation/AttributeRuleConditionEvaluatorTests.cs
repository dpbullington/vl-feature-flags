using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;
using VL.FeatureFlags.Infrastructure.Evaluation;

namespace VL.FeatureFlags.Infrastructure.IntegrationTests.Evaluation;

public sealed class AttributeRuleConditionEvaluatorTests
{
    private static readonly FlagKey FlagKey = new("test");
    private readonly AttributeRuleConditionEvaluator _sut = new();

    private static UserContext UserWith(string attribute, string value) =>
        new(attributes: new Dictionary<string, string> { [attribute] = value });

    [Fact]
    public void CanEvaluate_AttributeCondition_ReturnsTrue()
    {
        var cond = new AttributeCondition("x", AttributeOperator.Equals, "1");
        Assert.True(_sut.CanEvaluate(cond));
    }

    [Fact]
    public void CanEvaluate_PercentageCondition_ReturnsFalse()
    {
        var cond = new PercentageRolloutCondition(50);
        Assert.False(_sut.CanEvaluate(cond));
    }

    [Theory]
    [InlineData("US",  "US",  true)]
    [InlineData("US",  "uk",  false)]
    [InlineData("us",  "US",  true)]   // case-insensitive
    public void Equals_VariousCases(string attrValue, string condValue, bool expected)
    {
        var cond    = new AttributeCondition("country", AttributeOperator.Equals, condValue);
        var context = UserWith("country", attrValue);
        Assert.Equal(expected, _sut.Evaluate(cond, context, FlagKey));
    }

    [Theory]
    [InlineData("US",  "US",  false)]
    [InlineData("US",  "UK",  true)]
    public void NotEquals_VariousCases(string attrValue, string condValue, bool expected)
    {
        var cond    = new AttributeCondition("country", AttributeOperator.NotEquals, condValue);
        var context = UserWith("country", attrValue);
        Assert.Equal(expected, _sut.Evaluate(cond, context, FlagKey));
    }

    [Theory]
    [InlineData("premium-plan", "premium",   true)]
    [InlineData("basic-plan",   "premium",   false)]
    public void Contains_VariousCases(string attrValue, string condValue, bool expected)
    {
        var cond    = new AttributeCondition("plan", AttributeOperator.Contains, condValue);
        var context = UserWith("plan", attrValue);
        Assert.Equal(expected, _sut.Evaluate(cond, context, FlagKey));
    }

    [Theory]
    [InlineData("premium-user", "premium", true)]
    [InlineData("basic-user",   "premium", false)]
    public void StartsWith_VariousCases(string attrValue, string condValue, bool expected)
    {
        var cond    = new AttributeCondition("plan", AttributeOperator.StartsWith, condValue);
        var context = UserWith("plan", attrValue);
        Assert.Equal(expected, _sut.Evaluate(cond, context, FlagKey));
    }

    [Theory]
    [InlineData("user-vip",   "vip",   true)]
    [InlineData("user-basic", "vip",   false)]
    public void EndsWith_VariousCases(string attrValue, string condValue, bool expected)
    {
        var cond    = new AttributeCondition("tier", AttributeOperator.EndsWith, condValue);
        var context = UserWith("tier", attrValue);
        Assert.Equal(expected, _sut.Evaluate(cond, context, FlagKey));
    }

    [Theory]
    [InlineData("US",  "US,UK,DE", true)]
    [InlineData("DE",  "US,UK,DE", true)]
    [InlineData("FR",  "US,UK,DE", false)]
    [InlineData("us",  "US,UK,DE", true)]   // case-insensitive
    public void In_VariousCases(string attrValue, string condValue, bool expected)
    {
        var cond    = new AttributeCondition("country", AttributeOperator.In, condValue);
        var context = UserWith("country", attrValue);
        Assert.Equal(expected, _sut.Evaluate(cond, context, FlagKey));
    }

    [Fact]
    public void Evaluate_MissingAttribute_ReturnsFalse()
    {
        var cond    = new AttributeCondition("country", AttributeOperator.Equals, "US");
        var context = new UserContext(); // no attributes
        Assert.False(_sut.Evaluate(cond, context, FlagKey));
    }

    [Fact]
    public void Evaluate_WrongConditionType_Throws()
    {
        var cond    = new PercentageRolloutCondition(50);
        var context = new UserContext();
        Assert.Throws<InvalidOperationException>(() => _sut.Evaluate(cond, context, FlagKey));
    }
}
