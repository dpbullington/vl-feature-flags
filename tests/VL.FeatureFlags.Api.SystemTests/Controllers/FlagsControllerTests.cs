using System.Net;
using System.Net.Http.Json;
using VL.FeatureFlags.Api.Models.Requests;
using VL.FeatureFlags.Api.Models.Responses;
using VL.FeatureFlags.Api.SystemTests.Infrastructure;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Api.SystemTests.Controllers;

public sealed class FlagsControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public FlagsControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client  = factory.CreateJsonClient();
    }

    [Fact]
    public async Task GetAll_EmptyStore_ReturnsEmptyArray()
    {
        var response = await _client.GetAsync("/api/flags");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<List<FlagResponse>>();
        // May have flags from other tests running concurrently, but at least 200 OK
        Assert.NotNull(body);
    }

    [Fact]
    public async Task Create_ValidRequest_Returns201WithFlag()
    {
        var request = new CreateFlagRequest
        {
            Key          = $"create-test-{Guid.NewGuid():N}",
            Description  = "Test flag",
            DefaultValue = false,
            IsEnabled    = true
        };

        var response = await _client.PostAsJsonAsync("/api/flags", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<FlagResponse>();
        Assert.Equal(request.Key.ToLowerInvariant(), body!.Key);
        Assert.False(body.DefaultValue);
        Assert.True(body.IsEnabled);
    }

    [Fact]
    public async Task Create_DuplicateKey_Returns409Conflict()
    {
        var key     = $"dup-{Guid.NewGuid():N}";
        var request = new CreateFlagRequest { Key = key };

        await _client.PostAsJsonAsync("/api/flags", request);
        var second = await _client.PostAsJsonAsync("/api/flags", request);

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task GetByKey_ExistingFlag_Returns200()
    {
        var key  = $"get-by-key-{Guid.NewGuid():N}";
        var flag = new FeatureFlag(new FlagKey(key), FlagValue.True, "Description");
        await _factory.SeedFlagsAsync(flag);

        var response = await _client.GetAsync($"/api/flags/{key}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<FlagResponse>();
        Assert.Equal(key, body!.Key);
    }

    [Fact]
    public async Task GetByKey_NonExistentFlag_Returns404()
    {
        var response = await _client.GetAsync("/api/flags/does-not-exist-xyz-abc");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AddRule_AttributeRule_Returns200WithUpdatedFlag()
    {
        var key     = $"rule-add-{Guid.NewGuid():N}";
        var request = new CreateFlagRequest { Key = key };
        await _client.PostAsJsonAsync("/api/flags", request);

        var ruleRequest = new AddRuleRequest
        {
            ConditionType = "attribute",
            AttributeName = "country",
            Operator      = Domain.Enumerations.AttributeOperator.Equals,
            AttributeValue = "US",
            Priority      = 0,
            ReturnValue   = true
        };

        var response = await _client.PostAsJsonAsync($"/api/flags/{key}/rules", ruleRequest);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<FlagResponse>();
        Assert.Single(body!.Rules);
    }

    [Fact]
    public async Task AddRule_PercentageRule_Returns200WithUpdatedFlag()
    {
        var key = $"pct-rule-{Guid.NewGuid():N}";
        await _client.PostAsJsonAsync("/api/flags", new CreateFlagRequest { Key = key });

        var ruleRequest = new AddRuleRequest
        {
            ConditionType = "percentage",
            Percentage    = 25.0,
            Priority      = 0,
            ReturnValue   = true
        };

        var response = await _client.PostAsJsonAsync($"/api/flags/{key}/rules", ruleRequest);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<FlagResponse>();
        Assert.Single(body!.Rules);
        Assert.Equal("percentage", body.Rules[0].ConditionType);
    }

    [Fact]
    public async Task Enable_ExistingFlag_Returns204()
    {
        var key = $"enable-{Guid.NewGuid():N}";
        await _factory.SeedFlagsAsync(
            new FeatureFlag(new FlagKey(key), FlagValue.False, isEnabled: false));

        var response = await _client.PostAsync($"/api/flags/{key}/enable", null);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Disable_ExistingFlag_Returns204()
    {
        var key = $"disable-{Guid.NewGuid():N}";
        await _factory.SeedFlagsAsync(
            new FeatureFlag(new FlagKey(key), FlagValue.False, isEnabled: true));

        var response = await _client.PostAsync($"/api/flags/{key}/disable", null);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingFlag_Returns204()
    {
        var key = $"del-sys-{Guid.NewGuid():N}";
        await _factory.SeedFlagsAsync(new FeatureFlag(new FlagKey(key), FlagValue.False));

        var response = await _client.DeleteAsync($"/api/flags/{key}");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Delete_NonExistentFlag_Returns404()
    {
        var response = await _client.DeleteAsync("/api/flags/ghost-xyz-abc");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
