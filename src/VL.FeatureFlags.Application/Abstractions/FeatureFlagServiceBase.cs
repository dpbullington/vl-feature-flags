using VL.FeatureFlags.Application.Interfaces;
using VL.FeatureFlags.Domain.Interfaces;
using VL.FeatureFlags.Domain.ValueObjects;

namespace VL.FeatureFlags.Application.Abstractions;

/// <summary>
/// Provides shared infrastructure — repository and evaluator access — for concrete
/// application-layer service implementations. Derived types add evaluation or command logic
/// on top without re-declaring these dependencies.
/// </summary>
public abstract class FeatureFlagServiceBase : IFeatureFlagService
{
    /// <summary>
    /// Gets the repository used to load <see cref="Domain.Aggregates.FeatureFlag"/> aggregates.
    /// </summary>
    protected IFeatureFlagRepository Repository { get; }

    /// <summary>
    /// Gets the domain evaluator used to resolve flag values against a user context.
    /// </summary>
    protected IFeatureFlagEvaluator Evaluator { get; }

    /// <summary>
    /// Initialises the base service with required dependencies.
    /// </summary>
    /// <param name="repository">The flag repository.</param>
    /// <param name="evaluator">The flag evaluator.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when either <paramref name="repository"/> or <paramref name="evaluator"/> is <see langword="null"/>.
    /// </exception>
    protected FeatureFlagServiceBase(
        IFeatureFlagRepository repository,
        IFeatureFlagEvaluator evaluator)
    {
        ArgumentNullException.ThrowIfNull(repository, nameof(repository));
        ArgumentNullException.ThrowIfNull(evaluator, nameof(evaluator));
        Repository = repository;
        Evaluator = evaluator;
    }

    /// <inheritdoc />
    public abstract Task<EvaluationResult> EvaluateAsync(
        string flagName,
        UserContext context,
        CancellationToken cancellationToken = default);
}
