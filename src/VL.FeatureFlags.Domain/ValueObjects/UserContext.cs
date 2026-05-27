namespace VL.FeatureFlags.Domain.ValueObjects;

/// <summary>
/// Carries the identity and attributes of the user (or entity) for whom a feature flag
/// is being evaluated. Immutable by design — build a new instance to reflect changed state.
/// </summary>
public sealed class UserContext : IEquatable<UserContext>
{
    private readonly IReadOnlyDictionary<string, string> _attributes;

    /// <summary>
    /// Gets the stable, unique identifier for the user.
    /// Required for percentage-rollout stability; if <see langword="null"/>,
    /// percentage rollouts fall back to the flag's default value.
    /// </summary>
    public string? UserId { get; }

    /// <summary>
    /// Gets a read-only view of the user attributes used for targeting-rule evaluation
    /// (e.g. <c>country = "US"</c>, <c>plan = "premium"</c>).
    /// Attribute names are compared case-insensitively.
    /// </summary>
    public IReadOnlyDictionary<string, string> Attributes => _attributes;

    /// <summary>
    /// Initialises a <see cref="UserContext"/> with an optional user ID and optional attributes.
    /// </summary>
    /// <param name="userId">
    /// The stable user identifier used to compute percentage-rollout buckets.
    /// May be <see langword="null"/> for anonymous contexts.
    /// </param>
    /// <param name="attributes">
    /// Targeting attributes. Keys are normalised to lowercase. Defaults to an empty dictionary.
    /// </param>
    public UserContext(string? userId = null, IDictionary<string, string>? attributes = null)
    {
        UserId = userId?.Trim();

        // Normalise keys to lowercase for case-insensitive attribute matching
        _attributes = attributes is null
            ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, string>(
                attributes.ToDictionary(
                    kvp => kvp.Key.Trim().ToLowerInvariant(),
                    kvp => kvp.Value),
                StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Attempts to retrieve the value of a named attribute.
    /// </summary>
    /// <param name="attributeName">The attribute name (case-insensitive).</param>
    /// <param name="value">
    /// When this method returns <see langword="true"/>, contains the attribute value;
    /// otherwise <see langword="null"/>.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the attribute is present; <see langword="false"/> otherwise.
    /// </returns>
    public bool TryGetAttribute(string attributeName, out string? value) =>
        _attributes.TryGetValue(attributeName, out value);

    /// <inheritdoc />
    public bool Equals(UserContext? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        if (!string.Equals(UserId, other.UserId, StringComparison.Ordinal)) return false;
        if (_attributes.Count != other._attributes.Count) return false;

        foreach (var (key, value) in _attributes)
        {
            if (!other._attributes.TryGetValue(key, out var otherValue)) return false;
            if (!string.Equals(value, otherValue, StringComparison.Ordinal)) return false;
        }

        return true;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is UserContext other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(UserId, StringComparer.Ordinal);
        foreach (var kvp in _attributes.OrderBy(k => k.Key, StringComparer.Ordinal))
        {
            hash.Add(kvp.Key, StringComparer.Ordinal);
            hash.Add(kvp.Value, StringComparer.Ordinal);
        }
        return hash.ToHashCode();
    }

    /// <summary>Equality operator.</summary>
    public static bool operator ==(UserContext? left, UserContext? right) =>
        left?.Equals(right) ?? right is null;

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(UserContext? left, UserContext? right) => !(left == right);
}
