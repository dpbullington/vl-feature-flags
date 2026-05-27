namespace VL.FeatureFlags.Infrastructure.Repositories;

/// <summary>
/// Configuration options for <see cref="JsonFileFeatureFlagRepository"/>.
/// Bind from <c>appsettings.json</c> or environment variables via the options pattern.
/// </summary>
public sealed class JsonFileRepositoryOptions
{
    /// <summary>The configuration section key used by convention when binding.</summary>
    public const string SectionKey = "FeatureFlags:JsonFile";

    /// <summary>
    /// Gets or sets the absolute or relative path to the JSON file that stores flag definitions.
    /// </summary>
    /// <example><c>/etc/feature-flags/flags.json</c></example>
    public string FilePath { get; set; } = "feature-flags.json";
}
