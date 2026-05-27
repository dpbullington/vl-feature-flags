using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.ValueObjects;
using VL.FeatureFlags.Infrastructure.Repositories;

namespace VL.FeatureFlags.Infrastructure.IntegrationTests.Repositories;

public sealed class InMemoryFeatureFlagRepositoryTests
{
    private static FeatureFlag Flag(string key) =>
        new(new FlagKey(key), FlagValue.False);

    private readonly InMemoryFeatureFlagRepository _sut = new();

    [Fact]
    public async Task FindByKeyAsync_NonExistent_ReturnsNull()
    {
        var result = await _sut.FindByKeyAsync(new FlagKey("ghost"));
        Assert.Null(result);
    }

    [Fact]
    public async Task SaveAsync_ThenFind_ReturnsFlag()
    {
        var flag = Flag("my-flag");
        await _sut.SaveAsync(flag);

        var result = await _sut.FindByKeyAsync(new FlagKey("my-flag"));
        Assert.NotNull(result);
        Assert.Equal("my-flag", result!.Key.Value);
    }

    [Fact]
    public async Task SaveAsync_ExistingKey_Replaces()
    {
        var flag = Flag("flag-a");
        await _sut.SaveAsync(flag);

        var updated = new FeatureFlag(new FlagKey("flag-a"), FlagValue.True, "updated");
        await _sut.SaveAsync(updated);

        var result = await _sut.FindByKeyAsync(new FlagKey("flag-a"));
        Assert.Equal("updated", result!.Description);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllSavedFlags()
    {
        await _sut.SaveAsync(Flag("f1"));
        await _sut.SaveAsync(Flag("f2"));
        await _sut.SaveAsync(Flag("f3"));

        var all = await _sut.GetAllAsync();
        Assert.Equal(3, all.Count);
    }

    [Fact]
    public async Task DeleteAsync_ExistingKey_ReturnsTrueAndRemoves()
    {
        await _sut.SaveAsync(Flag("to-del"));

        var deleted = await _sut.DeleteAsync(new FlagKey("to-del"));
        Assert.True(deleted);

        var result = await _sut.FindByKeyAsync(new FlagKey("to-del"));
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_NonExistentKey_ReturnsFalse()
    {
        var deleted = await _sut.DeleteAsync(new FlagKey("ghost"));
        Assert.False(deleted);
    }

    [Fact]
    public async Task ExistsAsync_ExistingKey_ReturnsTrue()
    {
        await _sut.SaveAsync(Flag("exists"));
        Assert.True(await _sut.ExistsAsync(new FlagKey("exists")));
    }

    [Fact]
    public async Task ExistsAsync_NonExistentKey_ReturnsFalse()
    {
        Assert.False(await _sut.ExistsAsync(new FlagKey("ghost")));
    }

    [Fact]
    public async Task Constructor_WithSeedFlags_ReturnsThemAll()
    {
        var seeded = new InMemoryFeatureFlagRepository([Flag("s1"), Flag("s2")]);
        var all = await seeded.GetAllAsync();
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public async Task FindByKeyAsync_CaseInsensitive()
    {
        await _sut.SaveAsync(Flag("my-flag"));
        var result = await _sut.FindByKeyAsync(new FlagKey("MY-FLAG"));
        Assert.NotNull(result);
    }
}
