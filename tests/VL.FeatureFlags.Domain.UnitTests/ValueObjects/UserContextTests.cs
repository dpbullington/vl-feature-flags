using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.UnitTests.ValueObjects;

public sealed class UserContextTests
{
    [Fact]
    public void Constructor_NoArgs_EmptyAttributes()
    {
        var ctx = new UserContext();
        Assert.Null(ctx.UserId);
        Assert.Empty(ctx.Attributes);
    }

    [Fact]
    public void Constructor_WithUserId_StoredTrimmed()
    {
        var ctx = new UserContext("  user-1  ");
        Assert.Equal("user-1", ctx.UserId);
    }

    [Fact]
    public void Attributes_KeysNormalisedToLowercase()
    {
        var ctx = new UserContext(attributes: new Dictionary<string, string>
        {
            ["Country"] = "US",
            ["PLAN"]    = "premium"
        });
        Assert.True(ctx.TryGetAttribute("country", out var country));
        Assert.Equal("US", country);
        Assert.True(ctx.TryGetAttribute("plan", out var plan));
        Assert.Equal("premium", plan);
    }

    [Fact]
    public void TryGetAttribute_MissingAttribute_ReturnsFalse()
    {
        var ctx = new UserContext();
        Assert.False(ctx.TryGetAttribute("country", out _));
    }

    [Fact]
    public void TryGetAttribute_CaseInsensitive_ReturnsValue()
    {
        var ctx = new UserContext(attributes: new Dictionary<string, string> { ["country"] = "UK" });
        Assert.True(ctx.TryGetAttribute("COUNTRY", out var val));
        Assert.Equal("UK", val);
    }

    [Fact]
    public void Equality_SameUserAndAttributes_IsEqual()
    {
        var a = new UserContext("u1", new Dictionary<string, string> { ["country"] = "US" });
        var b = new UserContext("u1", new Dictionary<string, string> { ["Country"] = "US" });
        Assert.Equal(a, b);
    }

    [Fact]
    public void Equality_DifferentUserId_IsNotEqual()
    {
        var a = new UserContext("u1");
        var b = new UserContext("u2");
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Equality_DifferentAttributes_IsNotEqual()
    {
        var a = new UserContext("u1", new Dictionary<string, string> { ["country"] = "US" });
        var b = new UserContext("u1", new Dictionary<string, string> { ["country"] = "UK" });
        Assert.NotEqual(a, b);
    }
}
