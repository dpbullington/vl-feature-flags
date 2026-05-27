using System.Net;
using System.Net.Http.Json;
using VL.FeatureFlags.Api.Models.Requests;
using VL.FeatureFlags.Api.Models.Responses;
using VL.FeatureFlags.Api.SystemTests.Infrastructure;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Entities;
using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Api.SystemTests.Controllers;

public sealed class EvaluationControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public EvaluationControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client  = factory.CreateJsonClient();
    }

    [Fact]
    public async Task Evaluate_UnknownFlag_Returns200WithFlagNotFoundReason()
    {
        var request  = new EvaluateRequest { UserId = "user-1" };
        var response = await _client.PostAsJsonAsync("/api/flags/unknown-flag-xyz/evaluate", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<EvaluateResponse>();
        Assert.Equal("FlagNotFound", body!.Reason);
        Assert.False(body.Value);
    }

    [Fact]
    public async Task Evaluate_FlagWithNoRules_ReturnsDefault()
    {
        var flag = new FeatureFlag(new FlagKey("sys-default-flag"), FlagValue.True);
        await _factory.SeedFlagsAsync(flag);

        var request  = new EvaluateRequest { UserId = "any-user" };
        var response = await _client.PostAsJsonAsync("/api/flags/sys-default-flag/evaluate", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<EvaluateResponse>();
        Assert.Equal("Default", body!.Reason);
        Assert.True(body.Value);
    }

    [Fact]
    public async Task Evaluate_AttributeTargetedFlag_MatchingUser_ReturnsTrueWithReason()
    {
        var flag = new FeatureFlag(new FlagKey("sys-country-flag"), FlagValue.False);
        flag.AddRule(TargetingRule.Create(
            0,
            new AttributeCondition("country", AttributeOperator.Equals, "US"),
            FlagValue.True,
            "US users"));
        await _factory.SeedFlagsAsync(flag);

        var request = new EvaluateRequest
        {
            UserId     = "alice",
            Attributes = new Dictionary<string, string> { ["country"] = "US" }
        };
        var response = await _client.PostAsJsonAsync("/api/flags/sys-country-flag/evaluate", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<EvaluateResponse>();
        Assert.Equal("TargetingRuleMatch", body!.Reason);
        Assert.True(body.Value);
        Assert.Equal("US users", body.RuleDescription);
    }

    [Fact]
    public async Task Evaluate_AttributeTargetedFlag_NonMatchingUser_ReturnsDefault()
    {
        var flag = new FeatureFlag(new FlagKey("sys-country-flag-b"), FlagValue.False);
        flag.AddRule(TargetingRule.Create(
            0,
            new AttributeCondition("country", AttributeOperator.Equals, "US"),
            FlagValue.True));
        await _factory.SeedFlagsAsync(flag);

        var request = new EvaluateRequest
        {
            UserId     = "bob",
            Attributes = new Dictionary<string, string> { ["country"] = "UK" }
        };
        var response = await _client.PostAsJsonAsync("/api/flags/sys-country-flag-b/evaluate", request);

        var body = await response.Content.ReadFromJsonAsync<EvaluateResponse>();
        Assert.Equal("Default", body!.Reason);
        Assert.False(body.Value);
    }

    [Fact]
    public async Task Evaluate_DisabledFlag_ReturnsDefaultWithDisabledReason()
    {
        var flag = new FeatureFlag(new FlagKey("sys-disabled-flag"), FlagValue.False, isEnabled: false);
        flag.AddRule(TargetingRule.Create(
            0,
            new AttributeCondition("country", AttributeOperator.Equals, "US"),
            FlagValue.True));
        await _factory.SeedFlagsAsync(flag);

        var request = new EvaluateRequest
        {
            UserId     = "alice",
            Attributes = new Dictionary<string, string> { ["country"] = "US" }
        };
        var response = await _client.PostAsJsonAsync("/api/flags/sys-disabled-flag/evaluate", request);

        var body = await response.Content.ReadFromJsonAsync<EvaluateResponse>();
        Assert.Equal("FlagDisabled", body!.Reason);
        Assert.False(body.Value);
    }

    [Fact]
    public async Task Evaluate_PercentageRollout_StableForSameUser()
    {
        var flag = new FeatureFlag(new FlagKey("sys-stable-rollout"), FlagValue.False);
        flag.AddRule(TargetingRule.Create(0, new PercentageRolloutCondition(50), FlagValue.True));
        await _factory.SeedFlagsAsync(flag);

        var request = new EvaluateRequest { UserId = "stable-user-abc" };

        var results = new List<bool>();
        for (int i = 0; i < 10; i++)
        {
            var response = await _client.PostAsJsonAsync("/api/flags/sys-stable-rollout/evaluate", request);
            var body     = await response.Content.ReadFromJsonAsync<EvaluateResponse>();
            results.Add(body!.Value);
        }

        Assert.Single(results.Distinct()); // All evaluations must agree
    }
}
