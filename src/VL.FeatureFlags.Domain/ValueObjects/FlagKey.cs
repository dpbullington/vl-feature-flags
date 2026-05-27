namespace VL.FeatureFlags.Domain.ValueObjects;

/// <summary>
/// Strongly-typed value object that uniquely identifies a feature flag.
/// Keys are normalised to lowercase and trimmed so that comparisons are
/// case-insensitive and whitespace-insensitive.
/// </summary>
public sealed class FlagKey : IEquatable<FlagKey>
{
    /// <summary>Gets the normalised string value of the flag key.</summary>
    public string Value { get; }

    /// <summary>
    /// Initialises a new <see cref="FlagKey"/> with the given raw string.
    /// </summary>
    /// <param name="value">The raw flag name. Must be non-null and non-whitespace.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="value"/> is <see langword="null"/>, empty, or whitespace.
    /// </exception>
    public FlagKey(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(value));
        Value = value.Trim().ToLowerInvariant();
    }

    /// <summary>
    /// Implicitly converts a plain <see cref="string"/> to a <see cref="FlagKey"/>.
    /// </summary>
    /// <param name="value">The raw flag name.</param>
    public static implicit operator FlagKey(string value) => new(value);

    /// <summary>
    /// Implicitly converts a <see cref="FlagKey"/> to its underlying <see cref="string"/>.
    /// </summary>
    /// <param name="key">The flag key to convert.</param>
    public static implicit operator string(FlagKey key) => key.Value;

    /// <inheritdoc />
    public bool Equals(FlagKey? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return string.Equals(Value, other.Value, StringComparison.Ordinal);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is FlagKey other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => Value.GetHashCode(StringComparison.Ordinal);

    /// <summary>Returns the normalised key string.</summary>
    public override string ToString() => Value;

    /// <summary>Equality operator.</summary>
    public static bool operator ==(FlagKey? left, FlagKey? right) =>
        left?.Equals(right) ?? right is null;

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(FlagKey? left, FlagKey? right) => !(left == right);
}
