using Microsoft.AspNetCore.Mvc;
using VL.FeatureFlags.Api.Models.Requests;
using VL.FeatureFlags.Api.Models.Responses;
using VL.FeatureFlags.Application.Interfaces;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Entities;
using VL.FeatureFlags.Domain.Enumerations;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Api.Controllers;

/// <summary>
/// CRUD endpoints for managing feature flag definitions.
/// </summary>
[ApiController]
[Route("api/flags")]
public sealed class FlagsController : ControllerBase
{
    private readonly IFeatureFlagCommandService _commandService;

    /// <summary>
    /// Initialises a new <see cref="FlagsController"/>.
    /// </summary>
    /// <param name="commandService">The application-layer command service.</param>
    public FlagsController(IFeatureFlagCommandService commandService)
    {
        ArgumentNullException.ThrowIfNull(commandService, nameof(commandService));
        _commandService = commandService;
    }

    /// <summary>Returns all feature flags.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FlagResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<FlagResponse>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var flags = await _commandService.GetAllAsync(cancellationToken);
        return Ok(flags.Select(MapToResponse));
    }

    /// <summary>Returns a single feature flag by key.</summary>
    /// <param name="flagKey">The flag key (case-insensitive).</param>
    /// <param name="cancellationToken">Propagates notification that the request has been aborted.</param>
    [HttpGet("{flagKey}")]
    [ProducesResponseType(typeof(FlagResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FlagResponse>> GetByKeyAsync(
        string flagKey,
        CancellationToken cancellationToken)
    {
        var flag = await _commandService.FindByKeyAsync(new FlagKey(flagKey), cancellationToken);
        return flag is null ? NotFound() : Ok(MapToResponse(flag));
    }

    /// <summary>Creates a new feature flag.</summary>
    /// <param name="request">The flag creation request.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been aborted.</param>
    [HttpPost]
    [ProducesResponseType(typeof(FlagResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FlagResponse>> CreateAsync(
        [FromBody] CreateFlagRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var flag = await _commandService.CreateAsync(
                new FlagKey(request.Key),
                FlagValue.FromBool(request.DefaultValue),
                request.Description,
                request.IsEnabled,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetByKeyAsync),
                new { flagKey = flag.Key.Value },
                MapToResponse(flag));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails { Detail = ex.Message });
        }
    }

    /// <summary>Adds a targeting rule to an existing flag.</summary>
    /// <param name="flagKey">The key of the flag to update.</param>
    /// <param name="request">The rule to add.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been aborted.</param>
    [HttpPost("{flagKey}/rules")]
    [ProducesResponseType(typeof(FlagResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FlagResponse>> AddRuleAsync(
        string flagKey,
        [FromBody] AddRuleRequest request,
        CancellationToken cancellationToken)
    {
        RuleCondition condition;
        try
        {
            condition = BuildCondition(request);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails { Detail = ex.Message });
        }

        var rule = TargetingRule.Create(
            request.Priority,
            condition,
            FlagValue.FromBool(request.ReturnValue),
            request.Description);

        try
        {
            var flag = await _commandService.AddRuleAsync(
                new FlagKey(flagKey), rule, cancellationToken);
            return Ok(MapToResponse(flag));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>Removes a targeting rule from a flag.</summary>
    /// <param name="flagKey">The flag key.</param>
    /// <param name="ruleId">The rule ID to remove.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been aborted.</param>
    [HttpDelete("{flagKey}/rules/{ruleId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveRuleAsync(
        string flagKey,
        Guid ruleId,
        CancellationToken cancellationToken)
    {
        try
        {
            await _commandService.RemoveRuleAsync(new FlagKey(flagKey), ruleId, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>Enables a feature flag.</summary>
    /// <param name="flagKey">The flag key.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been aborted.</param>
    [HttpPost("{flagKey}/enable")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EnableAsync(string flagKey, CancellationToken cancellationToken)
    {
        try
        {
            await _commandService.EnableAsync(new FlagKey(flagKey), cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>Disables a feature flag.</summary>
    /// <param name="flagKey">The flag key.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been aborted.</param>
    [HttpPost("{flagKey}/disable")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DisableAsync(string flagKey, CancellationToken cancellationToken)
    {
        try
        {
            await _commandService.DisableAsync(new FlagKey(flagKey), cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>Permanently deletes a feature flag.</summary>
    /// <param name="flagKey">The flag key.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been aborted.</param>
    [HttpDelete("{flagKey}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(string flagKey, CancellationToken cancellationToken)
    {
        var deleted = await _commandService.DeleteAsync(new FlagKey(flagKey), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    // ── Private helpers ────────────────────────────────────────────────────────

    private static RuleCondition BuildCondition(AddRuleRequest request) =>
        request.ConditionType.ToLowerInvariant() switch
        {
            "attribute" => new AttributeCondition(
                request.AttributeName
                    ?? throw new ArgumentException("AttributeName is required for attribute conditions."),
                request.Operator
                    ?? throw new ArgumentException("Operator is required for attribute conditions."),
                request.AttributeValue
                    ?? throw new ArgumentException("AttributeValue is required for attribute conditions.")),

            "percentage" => new PercentageRolloutCondition(
                request.Percentage
                    ?? throw new ArgumentException("Percentage is required for percentage rollout conditions.")),

            _ => throw new ArgumentException($"Unknown condition type '{request.ConditionType}'.")
        };

    private static FlagResponse MapToResponse(FeatureFlag flag) => new()
    {
        Key          = flag.Key.Value,
        Description  = flag.Description,
        DefaultValue = flag.DefaultValue.Kind == FlagValueKind.Boolean
                       ? flag.DefaultValue.AsBool()
                       : bool.TryParse(flag.DefaultValue.AsString(), out var b) && b,
        IsEnabled    = flag.IsEnabled,
        Rules        = flag.Rules.Select(MapToRuleResponse).ToList()
    };

    private static RuleResponse MapToRuleResponse(TargetingRule rule)
    {
        var details = new Dictionary<string, string?>();
        string conditionType;

        switch (rule.Condition)
        {
            case AttributeCondition ac:
                conditionType = "attribute";
                details["attributeName"] = ac.AttributeName;
                details["operator"]      = ac.Operator.ToString();
                details["value"]         = ac.Value;
                break;
            case PercentageRolloutCondition prc:
                conditionType = "percentage";
                details["percentage"] = prc.Percentage.ToString("G");
                break;
            default:
                conditionType = rule.Condition.GetType().Name;
                break;
        }

        return new RuleResponse
        {
            Id               = rule.Id,
            Priority         = rule.Priority,
            Description      = rule.Description,
            ReturnValue      = rule.ReturnValue.Kind == FlagValueKind.Boolean
                               ? rule.ReturnValue.AsBool()
                               : bool.TryParse(rule.ReturnValue.AsString(), out var b) && b,
            ConditionType    = conditionType,
            ConditionDetails = details
        };
    }
}
