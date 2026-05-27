using Microsoft.AspNetCore.Mvc;
using VL.FeatureFlags.Api.Models.Requests;
using VL.FeatureFlags.Api.Models.Responses;
using VL.FeatureFlags.Application.Interfaces;
using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Api.Controllers;

/// <summary>
/// Exposes the feature-flag evaluation endpoint.
/// POST to this endpoint to resolve the value of a flag for a given user context.
/// </summary>
[ApiController]
[Route("api/flags")]
public sealed class EvaluationController : ControllerBase
{
    private readonly IFeatureFlagService _flagService;

    /// <summary>
    /// Initialises a new <see cref="EvaluationController"/>.
    /// </summary>
    /// <param name="flagService">The application-layer evaluation service.</param>
    public EvaluationController(IFeatureFlagService flagService)
    {
        ArgumentNullException.ThrowIfNull(flagService, nameof(flagService));
        _flagService = flagService;
    }

    /// <summary>
    /// Evaluates the named feature flag for the given user context.
    /// Always returns 200 OK — unknown flags return a safe Boolean <c>false</c> default
    /// rather than a 404, to prevent flag evaluation from becoming a breaking dependency.
    /// </summary>
    /// <param name="flagName">The flag key to evaluate (case-insensitive).</param>
    /// <param name="request">The user context for evaluation.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been aborted.</param>
    /// <returns>An <see cref="EvaluateResponse"/> containing the resolved value and reason.</returns>
    [HttpPost("{flagName}/evaluate")]
    [ProducesResponseType(typeof(EvaluateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EvaluateResponse>> EvaluateAsync(
        string flagName,
        [FromBody] EvaluateRequest request,
        CancellationToken cancellationToken)
    {
        var context = new UserContext(request.UserId, request.Attributes);
        var result = await _flagService.EvaluateAsync(flagName, context, cancellationToken);

        var value = result.Value.Kind == FlagValueKind.Boolean
            ? result.Value.AsBool()
            : bool.TryParse(result.Value.AsString(), out var parsed) && parsed;

        return Ok(new EvaluateResponse
        {
            FlagKey         = result.FlagKey.Value,
            Value           = value,
            Reason          = result.Reason.ToString(),
            RuleDescription = result.RuleDescription
        });
    }
}
