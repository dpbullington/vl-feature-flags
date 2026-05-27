using System.ComponentModel.DataAnnotations;

namespace VL.FeatureFlags.Api.Models.Requests;

/// <summary>
/// Request body for the flag evaluation endpoint.
/// </summary>
public sealed class EvaluateRequest
{
    /// <summary>
    /// Gets or sets the stable, unique identifier of the user being evaluated.
    /// Required for percentage-rollout stability.
    /// May be <see langword="null"/> for anonymous contexts, in which case percentage rollouts
    /// return the flag's default value.
    /// </summary>
    public string? UserId { get; set; }

    /// <summary>
    /// Gets or sets the key/value pairs used for attribute-based targeting rules
    /// (e.g. <c>{"country": "US", "plan": "premium"}</c>).
    /// </summary>
    public Dictionary<string, string> Attributes { get; set; } = [];
}
