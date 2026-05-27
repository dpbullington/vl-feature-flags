namespace VL.FeatureFlags.Domain.Enumerations;

/// <summary>
/// Discriminates the runtime type of a <see cref="ValueObjects.FlagValue"/>.
/// </summary>
public enum FlagValueKind
{
    /// <summary>A Boolean (<c>true</c>/<c>false</c>) flag value.</summary>
    Boolean,

    /// <summary>A string flag value.</summary>
    String,
}
