using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Entities;
using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;
using VL.FeatureFlags.Infrastructure.Evaluation;
using VL.FeatureFlags.Infrastructure.Hashing;

namespace VL.FeatureFlags.Infrastructure.IntegrationTests.Evaluation;

public sealed class DefaultFeatureFlagEvaluatorTests
{
    private readonly DefaultFeatureFlagEvaluator _sut;

    public DefaultFeatureFlagEvaluatorTests()
    {
        var hashProvider = new Sha256HashProvider();
        _sut = new DefaultFeatureFlagEvaluator(
        [
            new AttributeRuleConditionEvaluator(),
            new PercentageRolloutConditionEvaluator(hashProvider)
        ]);
    }

    // ── AC1: No targeting rules → default value ────────────────────────────

    [Fact]
    public async Task NoRules_ReturnsDefault_ForAnyUser()
    {
        var flag    = new FeatureFlag(new FlagKey("no-rules"), FlagValue.False);
        var context = new UserContext("any-user");

        var result = await _sut.EvaluateAsync(flag, context);

        Assert.Equal(EvaluationReason.Default, result.Reason);
        Assert.Equal(FlagValue.False, result.Value);
    }

    // ── AC2: Attribute targeting rule ─────────────────────────────────────

    [Fact]
    public async Task AttributeRule_MatchingUser_ReturnsRuleValue()
    {
        var flag = new FeatureFlag(new FlagKey("country-flag"), FlagValue.False);
        flag.AddRule(TargetingRule.Create(
            0,
            new AttributeCondition("country", AttributeOperator.Equals, "US"),
            FlagValue.True,
            "US users"));

        var usUser  = new UserContext("alice", new Dictionary<string, string> { ["country"] = "US" });
        var ukUser  = new UserContext("bob",   new Dictionary<string, string> { ["country"] = "UK" });

        var usResult = await _sut.EvaluateAsync(flag, usUser);
        var ukResult = await _sut.EvaluateAsync(flag, ukUser);

        Assert.Equal(EvaluationReason.TargetingRuleMatch, usResult.Reason);
        Assert.True(usResult.Value.AsBool());

        Assert.Equal(EvaluationReason.Default, ukResult.Reason);
        Assert.False(ukResult.Value.AsBool());
    }

    // ── AC3: Percentage rollout distribution ──────────────────────────────

    [Fact]
    public async Task PercentageRule_25Percent_RoughlyQuarterGetTrue()
    {
        var flag = new FeatureFlag(new FlagKey("rollout-25"), FlagValue.False);
        flag.AddRule(TargetingRule.Create(
            0,
            new PercentageRolloutCondition(25),
            FlagValue.True));

        var total     = 10_000;
        var trueCount = 0;

        for (int i = 0; i < total; i++)
        {
            var ctx    = new UserContext($"user-{i}");
            var result = await _sut.EvaluateAsync(flag, ctx);
            if (result.Value.AsBool()) trueCount++;
        }

        var ratio = (double)trueCount / total;
        Assert.True(ratio is >= 0.22 and <= 0.28,
            $"Expected ~25% but got {ratio:P1} ({trueCount}/{total})");
    }

    // ── AC4: Stability — same user always gets same result ─────────────────

    [Fact]
    public async Task SameUser_SameFlag_StableResult()
    {
        var flag = new FeatureFlag(new FlagKey("stable-flag"), FlagValue.False);
        flag.AddRule(TargetingRule.Create(0, new PercentageRolloutCondition(50), FlagValue.True));

        var context = new UserContext("stable-user");

        var results = new List<bool>();
        for (int i = 0; i < 100; i++)
        {
            var result = await _sut.EvaluateAsync(flag, context);
            results.Add(result.Value.AsBool());
        }

        Assert.True(results.Distinct().Count() == 1,
            "Stability violated: the same user got different results for the same flag.");
    }

    // ── Disabled flag ──────────────────────────────────────────────────────

    [Fact]
    public async Task DisabledFlag_ReturnsDefault_RegardlessOfRules()
    {
        var flag = new FeatureFlag(new FlagKey("off-flag"), FlagValue.False, isEnabled: false);
        flag.AddRule(TargetingRule.Create(
            0,
            new AttributeCondition("country", AttributeOperator.Equals, "US"),
            FlagValue.True));

        var usUser = new UserContext("alice", new Dictionary<string, string> { ["country"] = "US" });
        var result = await _sut.EvaluateAsync(flag, usUser);

        Assert.Equal(EvaluationReason.FlagDisabled, result.Reason);
        Assert.False(result.Value.AsBool());
    }

    // ── Rule priority ordering ─────────────────────────────────────────────

    [Fact]
    public async Task MultipleRules_FirstMatchWins_ByPriority()
    {
        var flag = new FeatureFlag(new FlagKey("priority-flag"), FlagValue.False);
        flag.AddRule(TargetingRule.Create(
            10,
            new AttributeCondition("country", AttributeOperator.Equals, "US"),
            FlagValue.FromString("rule-10")));

        flag.AddRule(TargetingRule.Create(
            1,
            new AttributeCondition("country", AttributeOperator.Equals, "US"),
            FlagValue.FromString("rule-1")));

        var usUser = new UserContext("alice", new Dictionary<string, string> { ["country"] = "US" });
        var result = await _sut.EvaluateAsync(flag, usUser);

        Assert.Equal("rule-1", result.Value.AsString());
    }

    // ── Null guard ─────────────────────────────────────────────────────────

    [Fact]
    public async Task EvaluateAsync_NullFlag_Throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _sut.EvaluateAsync(null!, new UserContext()));
    }

    [Fact]
    public async Task EvaluateAsync_NullContext_Throws()
    {
        var flag = new FeatureFlag(new FlagKey("f"), FlagValue.False);
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _sut.EvaluateAsync(flag, null!));
    }
}
