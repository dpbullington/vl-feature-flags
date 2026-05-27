using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;
using VL.FeatureFlags.Infrastructure.Evaluation;
using VL.FeatureFlags.Infrastructure.Hashing;

namespace VL.FeatureFlags.Infrastructure.IntegrationTests.Evaluation;

public sealed class PercentageRolloutConditionEvaluatorTests
{
    private static readonly FlagKey FlagKey = new("rollout-test");
    private readonly PercentageRolloutConditionEvaluator _sut = new(new Sha256HashProvider());

    [Fact]
    public void CanEvaluate_PercentageCondition_ReturnsTrue()
    {
        Assert.True(_sut.CanEvaluate(new PercentageRolloutCondition(50)));
    }

    [Fact]
    public void CanEvaluate_AttributeCondition_ReturnsFalse()
    {
        Assert.False(_sut.CanEvaluate(new AttributeCondition("x", AttributeOperator.Equals, "1")));
    }

    [Fact]
    public void Evaluate_NullUserId_ReturnsFalse()
    {
        var cond    = new PercentageRolloutCondition(100); // even 100% should return false for anonymous
        var context = new UserContext(); // no user ID
        Assert.False(_sut.Evaluate(cond, context, FlagKey));
    }

    [Fact]
    public void Evaluate_0Percent_AlwaysReturnsFalse()
    {
        var cond = new PercentageRolloutCondition(0);
        for (int i = 0; i < 100; i++)
        {
            var context = new UserContext($"user-{i}");
            Assert.False(_sut.Evaluate(cond, context, FlagKey));
        }
    }

    [Fact]
    public void Evaluate_100Percent_AlwaysReturnsTrue()
    {
        var cond = new PercentageRolloutCondition(100);
        for (int i = 0; i < 100; i++)
        {
            var context = new UserContext($"user-{i}");
            Assert.True(_sut.Evaluate(cond, context, FlagKey));
        }
    }

    [Fact]
    public void Evaluate_25Percent_RoughlyQuarterOfUsersGetTrue()
    {
        var cond  = new PercentageRolloutCondition(25);
        var total = 10_000;
        var trueCount = Enumerable.Range(0, total)
            .Count(i => _sut.Evaluate(cond, new UserContext($"user-{i}"), FlagKey));

        // 25% ± 3% tolerance
        var ratio = (double)trueCount / total;
        Assert.True(ratio is >= 0.22 and <= 0.28,
            $"Expected ~25% but got {ratio:P1} ({trueCount}/{total})");
    }

    [Fact]
    public void Evaluate_SameUser_SameFlag_StableAcrossMultipleCalls()
    {
        var cond    = new PercentageRolloutCondition(50);
        var context = new UserContext("stable-alice");

        var first  = _sut.Evaluate(cond, context, FlagKey);
        var second = _sut.Evaluate(cond, context, FlagKey);
        var third  = _sut.Evaluate(cond, context, FlagKey);

        Assert.Equal(first, second);
        Assert.Equal(second, third);
    }

    [Fact]
    public void Evaluate_SameUser_DifferentFlags_CanDifferInResult()
    {
        // The hash includes the flag key, so results can differ across flags for the same user.
        // Over many flags, the user should not always get the same answer.
        var cond = new PercentageRolloutCondition(50);
        var user = new UserContext("flag-varies-alice");

        var results = Enumerable.Range(0, 20)
            .Select(i => _sut.Evaluate(cond, user, new FlagKey($"flag-{i}")))
            .Distinct()
            .Count();

        Assert.True(results > 1, "Expected different results for different flags, but all were the same.");
    }

    [Fact]
    public void Evaluate_WrongConditionType_Throws()
    {
        var cond    = new AttributeCondition("x", AttributeOperator.Equals, "y");
        var context = new UserContext("alice");
        Assert.Throws<InvalidOperationException>(() => _sut.Evaluate(cond, context, FlagKey));
    }
}
