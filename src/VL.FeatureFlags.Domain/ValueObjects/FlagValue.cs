using VL.FeatureFlags.Domain.Enumerations;

namespace VL.FeatureFlags.Domain.ValueObjects;

/// <summary>
/// Discriminated-union value object that holds a typed feature flag value.
/// Supports <see cref="FlagValueKind.Boolean"/> and <see cref="FlagValueKind.String"/> variants.
/// Use the static factory methods <see cref="FromBool"/> and <see cref="FromString"/> to construct instances.
/// </summary>
public sealed class FlagValue : IEquatable<FlagValue>
{
    private readonly bool? _boolValue;
    private readonly string? _stringValue;

    /// <summary>Gets the kind of value stored in this instance.</summary>
    public FlagValueKind Kind { get; }

    private FlagValue(bool value)
    {
        Kind = FlagValueKind.Boolean;
        _boolValue = value;
    }

    private FlagValue(string value)
    {
        Kind = FlagValueKind.String;
        _stringValue = value;
    }

    /// <summary>Creates a Boolean-kind <see cref="FlagValue"/>.</summary>
    /// <param name="value">The Boolean value.</param>
    /// <returns>A new <see cref="FlagValue"/> wrapping <paramref name="value"/>.</returns>
    public static FlagValue FromBool(bool value) => new(value);

    /// <summary>Creates a String-kind <see cref="FlagValue"/>.</summary>
    /// <param name="value">The string value. Must not be <see langword="null"/>.</param>
    /// <returns>A new <see cref="FlagValue"/> wrapping <paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
    public static FlagValue FromString(string value)
    {
        ArgumentNullException.ThrowIfNull(value, nameof(value));
        return new(value);
    }

    /// <summary>A pre-built <see cref="FlagValue"/> representing Boolean <c>false</c>.</summary>
    public static readonly FlagValue False = FromBool(false);

    /// <summary>A pre-built <see cref="FlagValue"/> representing Boolean <c>true</c>.</summary>
    public static readonly FlagValue True = FromBool(true);

    /// <summary>
    /// Returns the Boolean value stored in this instance.
    /// </summary>
    /// <returns>The stored <see cref="bool"/>.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when <see cref="Kind"/> is not <see cref="FlagValueKind.Boolean"/>.
    /// </exception>
    public bool AsBool() =>
        Kind == FlagValueKind.Boolean
            ? _boolValue!.Value
            : throw new InvalidOperationException(
                $"Cannot read a Boolean value from a FlagValue of kind '{Kind}'.");

    /// <summary>
    /// Returns the string value stored in this instance.
    /// </summary>
    /// <returns>The stored <see cref="string"/>.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when <see cref="Kind"/> is not <see cref="FlagValueKind.String"/>.
    /// </exception>
    public string AsString() =>
        Kind == FlagValueKind.String
            ? _stringValue!
            : throw new InvalidOperationException(
                $"Cannot read a String value from a FlagValue of kind '{Kind}'.");

    /// <summary>
    /// Returns a raw <see cref="object"/> representation of the stored value.
    /// Useful for serialisation or generic rendering without knowing the kind.
    /// </summary>
    public object AsObject() => Kind switch
    {
        FlagValueKind.Boolean => _boolValue!.Value,
        FlagValueKind.String  => _stringValue!,
        _                     => throw new InvalidOperationException($"Unknown FlagValueKind '{Kind}'.")
    };

    /// <inheritdoc />
    public bool Equals(FlagValue? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (Kind != other.Kind) return false;
        return Kind switch
        {
            FlagValueKind.Boolean => _boolValue == other._boolValue,
            FlagValueKind.String  => _stringValue == other._stringValue,
            _                     => false
        };
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is FlagValue other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => Kind switch
    {
        FlagValueKind.Boolean => HashCode.Combine(Kind, _boolValue),
        FlagValueKind.String  => HashCode.Combine(Kind, _stringValue),
        _                     => Kind.GetHashCode()
    };

    /// <summary>Returns a human-readable representation, e.g. <c>Boolean(true)</c>.</summary>
    public override string ToString() => Kind switch
    {
        FlagValueKind.Boolean => $"Boolean({_boolValue})",
        FlagValueKind.String  => $"String({_stringValue})",
        _                     => Kind.ToString()
    };

    /// <summary>Equality operator.</summary>
    public static bool operator ==(FlagValue? left, FlagValue? right) =>
        left?.Equals(right) ?? right is null;

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(FlagValue? left, FlagValue? right) => !(left == right);
}
