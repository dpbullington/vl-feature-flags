using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Domain.UnitTests.ValueObjects;

public sealed class FlagValueTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FromBool_StoresCorrectValue(bool value)
    {
        var fv = FlagValue.FromBool(value);
        Assert.Equal(FlagValueKind.Boolean, fv.Kind);
        Assert.Equal(value, fv.AsBool());
    }

    [Fact]
    public void FromString_StoresCorrectValue()
    {
        var fv = FlagValue.FromString("premium");
        Assert.Equal(FlagValueKind.String, fv.Kind);
        Assert.Equal("premium", fv.AsString());
    }

    [Fact]
    public void FromString_ThrowsForNull()
    {
        Assert.Throws<ArgumentNullException>(() => FlagValue.FromString(null!));
    }

    [Fact]
    public void AsBool_OnStringKind_ThrowsInvalidOperation()
    {
        var fv = FlagValue.FromString("hello");
        Assert.Throws<InvalidOperationException>(() => fv.AsBool());
    }

    [Fact]
    public void AsString_OnBoolKind_ThrowsInvalidOperation()
    {
        var fv = FlagValue.FromBool(true);
        Assert.Throws<InvalidOperationException>(() => fv.AsString());
    }

    [Fact]
    public void AsObject_BoolKind_ReturnsBool()
    {
        var fv = FlagValue.FromBool(true);
        var obj = fv.AsObject();
        Assert.IsType<bool>(obj);
        Assert.True((bool)obj);
    }

    [Fact]
    public void AsObject_StringKind_ReturnsString()
    {
        var fv = FlagValue.FromString("hello");
        var obj = fv.AsObject();
        Assert.IsType<string>(obj);
        Assert.Equal("hello", (string)obj);
    }

    [Fact]
    public void StaticFalse_IsBoolFalse()
    {
        Assert.Equal(FlagValueKind.Boolean, FlagValue.False.Kind);
        Assert.False(FlagValue.False.AsBool());
    }

    [Fact]
    public void StaticTrue_IsBoolTrue()
    {
        Assert.Equal(FlagValueKind.Boolean, FlagValue.True.Kind);
        Assert.True(FlagValue.True.AsBool());
    }

    [Fact]
    public void Equality_SameBoolValue_IsEqual()
    {
        Assert.Equal(FlagValue.FromBool(true), FlagValue.FromBool(true));
        Assert.True(FlagValue.FromBool(true) == FlagValue.FromBool(true));
    }

    [Fact]
    public void Equality_DifferentKind_IsNotEqual()
    {
        var boolFv   = FlagValue.FromBool(false);
        var stringFv = FlagValue.FromString("false");
        Assert.NotEqual(boolFv, stringFv);
    }

    [Fact]
    public void Equality_DifferentBoolValue_IsNotEqual()
    {
        Assert.NotEqual(FlagValue.FromBool(true), FlagValue.FromBool(false));
        Assert.True(FlagValue.FromBool(true) != FlagValue.FromBool(false));
    }

    [Fact]
    public void ToString_Boolean_ContainsKindAndValue()
    {
        var fv = FlagValue.FromBool(true);
        Assert.Contains("Boolean", fv.ToString());
        Assert.Contains("True", fv.ToString());
    }
}
