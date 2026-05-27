namespace VL.FeatureFlags.Api.Models.Responses;

/// <summary>
/// Response body returned by the flag evaluation endpoint.
/// </summary>
public sealed class EvaluateResponse
{
    /// <summary>Gets or sets the flag key that was evaluated.</summary>
    public string FlagKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the resolved Boolean value.</summary>
    public bool Value { get; set; }

    /// <summary>
    /// Gets or sets the string representation of the <see cref="Domain.Enumerations.EvaluationReason"/>
    /// that explains why this value was returned.
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the matching targeting rule, if any.
    /// <see langword="null"/> when no rule was matched.
    /// </summary>
    public string? RuleDescription { get; set; }
}
