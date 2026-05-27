using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.UnitTests.ValueObjects;

public sealed class FlagKeyTests
{
    [Fact]
    public void Constructor_NormalisesToLowercase()
    {
        var key = new FlagKey("Dark-Mode");
        Assert.Equal("dark-mode", key.Value);
    }

    [Fact]
    public void Constructor_TrimsWhitespace()
    {
        var key = new FlagKey("  my-flag  ");
        Assert.Equal("my-flag", key.Value);
    }

    [Fact]
    public void Constructor_ThrowsForNull()
    {
        Assert.Throws<ArgumentNullException>(() => new FlagKey(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ThrowsForEmptyOrWhitespace(string value)
    {
        Assert.Throws<ArgumentException>(() => new FlagKey(value));
    }

    [Fact]
    public void Equality_SameValue_IsEqual()
    {
        var a = new FlagKey("flag");
        var b = new FlagKey("FLAG");
        Assert.Equal(a, b);
        Assert.True(a == b);
    }

    [Fact]
    public void Equality_DifferentValue_IsNotEqual()
    {
        var a = new FlagKey("flag-a");
        var b = new FlagKey("flag-b");
        Assert.NotEqual(a, b);
        Assert.True(a != b);
    }

    [Fact]
    public void ImplicitConversion_FromString_Works()
    {
        FlagKey key = "My-Flag";
        Assert.Equal("my-flag", key.Value);
    }

    [Fact]
    public void ImplicitConversion_ToString_Works()
    {
        var key = new FlagKey("my-flag");
        string value = key;
        Assert.Equal("my-flag", value);
    }

    [Fact]
    public void GetHashCode_EqualKeys_SameHash()
    {
        var a = new FlagKey("flag");
        var b = new FlagKey("FLAG");
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void ToString_ReturnsNormalisedValue()
    {
        var key = new FlagKey("My-Flag");
        Assert.Equal("my-flag", key.ToString());
    }
}
