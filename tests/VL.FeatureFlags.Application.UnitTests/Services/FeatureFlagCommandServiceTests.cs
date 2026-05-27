using VL.FeatureFlags.Application.Services;
using VL.FeatureFlags.Application.UnitTests.TestDoubles;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Entities;
using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Application.UnitTests.Services;

public sealed class FeatureFlagCommandServiceTests
{
    private readonly FakeFeatureFlagRepository  _repository = new();
    private readonly FeatureFlagCommandService  _sut;

    public FeatureFlagCommandServiceTests()
    {
        _sut = new FeatureFlagCommandService(_repository);
    }

    [Fact]
    public async Task CreateAsync_NewFlag_PersistsAndReturnsFlag()
    {
        var flag = await _sut.CreateAsync(
            new FlagKey("new-flag"), FlagValue.False, "My flag", true);

        Assert.Equal("new-flag", flag.Key.Value);
        Assert.Equal(FlagValue.False, flag.DefaultValue);
        Assert.True(flag.IsEnabled);
        Assert.Equal(1, _repository.Count);
    }

    [Fact]
    public async Task CreateAsync_DuplicateKey_ThrowsInvalidOperation()
    {
        await _sut.CreateAsync(new FlagKey("dup"), FlagValue.False);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _sut.CreateAsync(new FlagKey("dup"), FlagValue.True));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllFlags()
    {
        await _sut.CreateAsync(new FlagKey("flag-1"), FlagValue.False);
        await _sut.CreateAsync(new FlagKey("flag-2"), FlagValue.True);

        var all = await _sut.GetAllAsync();
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public async Task FindByKeyAsync_ExistingFlag_ReturnsFlag()
    {
        await _sut.CreateAsync(new FlagKey("exists"), FlagValue.False);

        var flag = await _sut.FindByKeyAsync(new FlagKey("exists"));

        Assert.NotNull(flag);
        Assert.Equal("exists", flag!.Key.Value);
    }

    [Fact]
    public async Task FindByKeyAsync_NonExistentFlag_ReturnsNull()
    {
        var flag = await _sut.FindByKeyAsync(new FlagKey("ghost"));
        Assert.Null(flag);
    }

    [Fact]
    public async Task AddRuleAsync_ValidFlag_AddsAndPersistsRule()
    {
        var created = await _sut.CreateAsync(new FlagKey("with-rule"), FlagValue.False);
        var rule = TargetingRule.Create(
            0,
            new AttributeCondition("country", AttributeOperator.Equals, "US"),
            FlagValue.True);

        var updated = await _sut.AddRuleAsync(created.Key, rule);

        Assert.Single(updated.Rules);
    }

    [Fact]
    public async Task AddRuleAsync_NonExistentFlag_ThrowsKeyNotFound()
    {
        var rule = TargetingRule.Create(
            0,
            new AttributeCondition("x", AttributeOperator.Equals, "y"),
            FlagValue.True);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _sut.AddRuleAsync(new FlagKey("ghost"), rule));
    }

    [Fact]
    public async Task RemoveRuleAsync_ExistingRule_RemovesIt()
    {
        var flag = await _sut.CreateAsync(new FlagKey("flag-r"), FlagValue.False);
        var rule = TargetingRule.Create(0, new AttributeCondition("x", AttributeOperator.Equals, "1"), FlagValue.True);
        await _sut.AddRuleAsync(flag.Key, rule);

        var removed = await _sut.RemoveRuleAsync(flag.Key, rule.Id);

        Assert.True(removed);
        var reloaded = await _sut.FindByKeyAsync(flag.Key);
        Assert.Empty(reloaded!.Rules);
    }

    [Fact]
    public async Task EnableAsync_DisabledFlag_EnablesIt()
    {
        var flag = await _sut.CreateAsync(new FlagKey("disabled"), FlagValue.False, isEnabled: false);
        await _sut.EnableAsync(flag.Key);

        var reloaded = await _sut.FindByKeyAsync(flag.Key);
        Assert.True(reloaded!.IsEnabled);
    }

    [Fact]
    public async Task DisableAsync_EnabledFlag_DisablesIt()
    {
        var flag = await _sut.CreateAsync(new FlagKey("enabled"), FlagValue.False, isEnabled: true);
        await _sut.DisableAsync(flag.Key);

        var reloaded = await _sut.FindByKeyAsync(flag.Key);
        Assert.False(reloaded!.IsEnabled);
    }

    [Fact]
    public async Task DeleteAsync_ExistingFlag_ReturnsTrueAndRemoves()
    {
        await _sut.CreateAsync(new FlagKey("to-delete"), FlagValue.False);
        var deleted = await _sut.DeleteAsync(new FlagKey("to-delete"));
        Assert.True(deleted);
        Assert.Equal(0, _repository.Count);
    }

    [Fact]
    public async Task DeleteAsync_NonExistentFlag_ReturnsFalse()
    {
        var deleted = await _sut.DeleteAsync(new FlagKey("ghost"));
        Assert.False(deleted);
    }

    [Fact]
    public async Task EnableAsync_NonExistentFlag_ThrowsKeyNotFound()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _sut.EnableAsync(new FlagKey("ghost")));
    }

    [Fact]
    public async Task DisableAsync_NonExistentFlag_ThrowsKeyNotFound()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _sut.DisableAsync(new FlagKey("ghost")));
    }
}
