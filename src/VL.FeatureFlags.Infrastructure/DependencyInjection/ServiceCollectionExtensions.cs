using Microsoft.Extensions.DependencyInjection;
using VL.FeatureFlags.Domain.Interfaces;
using VL.FeatureFlags.Infrastructure.Evaluation;
using VL.FeatureFlags.Infrastructure.Hashing;
using VL.FeatureFlags.Infrastructure.Repositories;

namespace VL.FeatureFlags.Infrastructure.DependencyInjection;

/// <summary>
/// Extension methods for registering Infrastructure-layer services with the
/// Microsoft Dependency Injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers Infrastructure services backed by an in-memory repository.
    /// Ideal for tests, embedded usage, and Lambda functions that pre-load flags at startup.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <returns>The same <paramref name="services"/> for chaining.</returns>
    public static IServiceCollection AddFeatureFlagInfrastructureInMemory(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services, nameof(services));
        services.AddEvaluationPipeline();
        services.AddSingleton<IFeatureFlagRepository, InMemoryFeatureFlagRepository>();
        return services;
    }

    /// <summary>
    /// Registers Infrastructure services backed by a JSON file repository.
    /// The file path is read from <see cref="JsonFileRepositoryOptions"/> (section
    /// <c>FeatureFlags:JsonFile</c> by convention).
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="configureOptions">
    /// Optional action to configure <see cref="JsonFileRepositoryOptions"/> in code.
    /// </param>
    /// <returns>The same <paramref name="services"/> for chaining.</returns>
    public static IServiceCollection AddFeatureFlagInfrastructureJsonFile(
        this IServiceCollection services,
        Action<JsonFileRepositoryOptions>? configureOptions = null)
    {
        ArgumentNullException.ThrowIfNull(services, nameof(services));

        if (configureOptions is not null)
            services.Configure(configureOptions);

        services.AddEvaluationPipeline();
        services.AddSingleton<IFeatureFlagRepository, JsonFileFeatureFlagRepository>();
        return services;
    }

    /// <summary>
    /// Registers the shared evaluation pipeline (hash provider, condition evaluators, flag evaluator).
    /// Called internally by both repository registration helpers.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    private static void AddEvaluationPipeline(this IServiceCollection services)
    {
        services.AddSingleton<IHashProvider, Sha256HashProvider>();
        services.AddSingleton<IRuleConditionEvaluator, AttributeRuleConditionEvaluator>();
        services.AddSingleton<IRuleConditionEvaluator, PercentageRolloutConditionEvaluator>();
        services.AddSingleton<IFeatureFlagEvaluator, DefaultFeatureFlagEvaluator>();
    }
}
