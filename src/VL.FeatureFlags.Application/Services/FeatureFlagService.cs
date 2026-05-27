using VL.FeatureFlags.Application.Abstractions;
using VL.FeatureFlags.Domain.Interfaces;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Application.Services;

/// <summary>
/// Default implementation of the evaluation service.
/// Resolves the flag from the repository and delegates to the domain evaluator.
/// Returns a safe default when the flag is not found — it never throws for missing flags.
/// </summary>
public sealed class FeatureFlagService : FeatureFlagServiceBase
{
    /// <summary>
    /// Initialises a new <see cref="FeatureFlagService"/> with its required dependencies.
    /// </summary>
    /// <param name="repository">The flag repository.</param>
    /// <param name="evaluator">The domain evaluator.</param>
    public FeatureFlagService(
        IFeatureFlagRepository repository,
        IFeatureFlagEvaluator evaluator)
        : base(repository, evaluator) { }

    /// <summary>
    /// Evaluates the named flag for the given context.
    /// If the flag does not exist, returns an <see cref="EvaluationResult"/> with reason
    /// <c>FlagNotFound</c> and a Boolean <c>false</c> safe default — no exception is thrown.
    /// </summary>
    /// <inheritdoc />
    public override async Task<EvaluationResult> EvaluateAsync(
        string flagName,
        UserContext context,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(flagName, nameof(flagName));
        ArgumentNullException.ThrowIfNull(context, nameof(context));

        var flagKey = new FlagKey(flagName);
        var flag = await Repository.FindByKeyAsync(flagKey, cancellationToken).ConfigureAwait(false);

        if (flag is null)
            return EvaluationResult.NotFound(flagKey);

        return await Evaluator.EvaluateAsync(flag, context, cancellationToken).ConfigureAwait(false);
    }
}
