using VL.FeatureFlags.Application.Services;
using VL.FeatureFlags.Application.UnitTests.TestDoubles;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Application.UnitTests.Services;

public sealed class FeatureFlagServiceTests
{
    private readonly FakeFeatureFlagRepository _repository = new();
    private readonly FakeFeatureFlagEvaluator  _evaluator  = new();
    private readonly FeatureFlagService        _sut;

    public FeatureFlagServiceTests()
    {
        _sut = new FeatureFlagService(_repository, _evaluator);
    }

    [Fact]
    public async Task EvaluateAsync_UnknownFlag_ReturnsFlagNotFound()
    {
        var result = await _sut.EvaluateAsync("unknown-flag", new UserContext());

        Assert.Equal(EvaluationReason.FlagNotFound, result.Reason);
        Assert.Equal(FlagValue.False, result.Value);
    }

    [Fact]
    public async Task EvaluateAsync_KnownFlag_DelegatesToEvaluator()
    {
        var flag = new FeatureFlag(new FlagKey("beta"), FlagValue.True);
        _repository.Seed(flag);

        var expected = EvaluationResult.Default(flag.Key, FlagValue.True);
        // Evaluator returns default (no override set)

        var result = await _sut.EvaluateAsync("beta", new UserContext());

        Assert.Equal(EvaluationReason.Default, result.Reason);
        Assert.Equal(FlagValue.True, result.Value);
    }

    [Fact]
    public async Task EvaluateAsync_EvaluatorReturnsOverride_PropagatesResult()
    {
        var flag = new FeatureFlag(new FlagKey("feature-x"), FlagValue.False);
        _repository.Seed(flag);

        var overrideResult = new EvaluationResult(
            flag.Key, FlagValue.True, EvaluationReason.TargetingRuleMatch, "VIP users");
        _evaluator.ResultOverride = overrideResult;

        var result = await _sut.EvaluateAsync("feature-x", new UserContext("user-1"));

        Assert.Equal(EvaluationReason.TargetingRuleMatch, result.Reason);
        Assert.True(result.Value.AsBool());
        Assert.Equal("VIP users", result.RuleDescription);
    }

    [Fact]
    public async Task EvaluateAsync_FlagNameCaseInsensitive_FindsFlag()
    {
        var flag = new FeatureFlag(new FlagKey("my-flag"), FlagValue.True);
        _repository.Seed(flag);

        var result = await _sut.EvaluateAsync("MY-FLAG", new UserContext());

        Assert.NotEqual(EvaluationReason.FlagNotFound, result.Reason);
    }

    [Fact]
    public async Task EvaluateAsync_NullFlagName_ThrowsArgumentNullException()
    {
        // ArgumentException.ThrowIfNullOrWhiteSpace throws ArgumentNullException for null.
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _sut.EvaluateAsync(null!, new UserContext()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EvaluateAsync_EmptyOrWhitespaceFlagName_ThrowsArgumentException(string name)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _sut.EvaluateAsync(name, new UserContext()));
    }

    [Fact]
    public async Task EvaluateAsync_NullContext_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _sut.EvaluateAsync("some-flag", null!));
    }
}
