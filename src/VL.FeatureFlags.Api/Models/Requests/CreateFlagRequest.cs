using System.ComponentModel.DataAnnotations;

namespace VL.FeatureFlags.Api.Models.Requests;

/// <summary>
/// Request body for creating a new feature flag.
/// </summary>
public sealed class CreateFlagRequest
{
    /// <summary>
    /// Gets or sets the flag key (unique identifier).
    /// Case-insensitive; will be normalised to lowercase internally.
    /// </summary>
    [Required]
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional human-readable description of the flag's purpose.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the default Boolean value returned when no targeting rule matches.
    /// Defaults to <see langword="false"/>.
    /// </summary>
    public bool DefaultValue { get; set; } = false;

    /// <summary>
    /// Gets or sets a value indicating whether the flag is active on creation.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    public bool IsEnabled { get; set; } = true;
}
