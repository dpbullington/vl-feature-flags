using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Entities;
using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;
using VL.FeatureFlags.Infrastructure.Repositories;

namespace VL.FeatureFlags.Infrastructure.IntegrationTests.Repositories;

/// <summary>
/// Integration tests for <see cref="JsonFileFeatureFlagRepository"/>.
/// Each test method uses its own temp file, cleaned up in Dispose.
/// </summary>
public sealed class JsonFileFeatureFlagRepositoryTests : IDisposable
{
    private readonly string _tempFile = Path.Combine(Path.GetTempPath(), $"flags-{Guid.NewGuid()}.json");

    private JsonFileFeatureFlagRepository BuildSut() =>
        new(Options.Create(new JsonFileRepositoryOptions { FilePath = _tempFile }),
            NullLogger<JsonFileFeatureFlagRepository>.Instance);

    private static FeatureFlag SimpleFlag(string key, bool defaultValue = false) =>
        new(new FlagKey(key), FlagValue.FromBool(defaultValue));

    [Fact]
    public async Task GetAllAsync_NoFile_ReturnsEmpty()
    {
        var sut    = BuildSut();
        var result = await sut.GetAllAsync();
        Assert.Empty(result);
    }

    [Fact]
    public async Task SaveAndFind_RoundTrips_BooleanFlag()
    {
        var sut  = BuildSut();
        var flag = SimpleFlag("bool-flag", true);
        await sut.SaveAsync(flag);

        var loaded = await sut.FindByKeyAsync(new FlagKey("bool-flag"));
        Assert.NotNull(loaded);
        Assert.True(loaded!.DefaultValue.AsBool());
    }

    [Fact]
    public async Task SaveAndFind_RoundTrips_FlagWithAttributeRule()
    {
        var sut  = BuildSut();
        var flag = SimpleFlag("rule-flag");
        flag.AddRule(TargetingRule.Create(
            0,
            new AttributeCondition("country", AttributeOperator.Equals, "US"),
            FlagValue.True,
            "US users"));

        await sut.SaveAsync(flag);
        var loaded = await sut.FindByKeyAsync(new FlagKey("rule-flag"));

        Assert.NotNull(loaded);
        Assert.Single(loaded!.Rules);
        var rule = loaded.Rules[0];
        Assert.IsType<AttributeCondition>(rule.Condition);
        var cond = (AttributeCondition)rule.Condition;
        Assert.Equal("country", cond.AttributeName);
        Assert.Equal(AttributeOperator.Equals, cond.Operator);
        Assert.Equal("US", cond.Value);
    }

    [Fact]
    public async Task SaveAndFind_RoundTrips_FlagWithPercentageRule()
    {
        var sut  = BuildSut();
        var flag = SimpleFlag("pct-flag");
        flag.AddRule(TargetingRule.Create(0, new PercentageRolloutCondition(30), FlagValue.True));

        await sut.SaveAsync(flag);
        var loaded = await sut.FindByKeyAsync(new FlagKey("pct-flag"));

        Assert.NotNull(loaded);
        var rule = loaded!.Rules[0];
        Assert.IsType<PercentageRolloutCondition>(rule.Condition);
        var cond = (PercentageRolloutCondition)rule.Condition;
        Assert.Equal(30.0, cond.Percentage);
    }

    [Fact]
    public async Task SaveAsync_ExistingFlag_UpdatesInPlace()
    {
        var sut  = BuildSut();
        await sut.SaveAsync(SimpleFlag("update-me", false));

        var updated = new FeatureFlag(new FlagKey("update-me"), FlagValue.True, "updated");
        await sut.SaveAsync(updated);

        var all = await sut.GetAllAsync();
        Assert.Single(all); // not duplicated

        var loaded = await sut.FindByKeyAsync(new FlagKey("update-me"));
        Assert.True(loaded!.DefaultValue.AsBool());
        Assert.Equal("updated", loaded.Description);
    }

    [Fact]
    public async Task DeleteAsync_ExistingFlag_RemovesIt()
    {
        var sut = BuildSut();
        await sut.SaveAsync(SimpleFlag("del-me"));

        var deleted = await sut.DeleteAsync(new FlagKey("del-me"));
        Assert.True(deleted);

        var result = await sut.FindByKeyAsync(new FlagKey("del-me"));
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_NonExistentFlag_ReturnsFalse()
    {
        var sut     = BuildSut();
        var deleted = await sut.DeleteAsync(new FlagKey("ghost"));
        Assert.False(deleted);
    }

    [Fact]
    public async Task FindByKeyAsync_NonExistent_ReturnsNull()
    {
        var sut    = BuildSut();
        var result = await sut.FindByKeyAsync(new FlagKey("ghost"));
        Assert.Null(result);
    }

    [Fact]
    public async Task Persistence_SurvivesNewInstance()
    {
        // Write with one instance
        var sut1 = BuildSut();
        await sut1.SaveAsync(SimpleFlag("persistent-flag", true));

        // Read with a fresh instance pointing at the same file
        var sut2   = BuildSut();
        var loaded = await sut2.FindByKeyAsync(new FlagKey("persistent-flag"));

        Assert.NotNull(loaded);
        Assert.True(loaded!.DefaultValue.AsBool());
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (File.Exists(_tempFile)) File.Delete(_tempFile);
        var tmp = _tempFile + ".tmp";
        if (File.Exists(tmp)) File.Delete(tmp);
    }
}
