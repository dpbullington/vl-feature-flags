using Microsoft.Extensions.DependencyInjection;
using VL.FeatureFlags.Application.Interfaces;
using VL.FeatureFlags.Application.Services;

namespace VL.FeatureFlags.Application.DependencyInjection;

/// <summary>
/// Extension methods for registering Application-layer services with the
/// Microsoft Dependency Injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Application layer services:
    /// <list type="bullet">
    ///   <item><see cref="IFeatureFlagService"/> → <see cref="FeatureFlagService"/></item>
    ///   <item><see cref="IFeatureFlagCommandService"/> → <see cref="FeatureFlagCommandService"/></item>
    /// </list>
    /// The Infrastructure layer must be registered separately (it provides the concrete
    /// <c>IFeatureFlagRepository</c> and <c>IFeatureFlagEvaluator</c> implementations).
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <returns>The same <paramref name="services"/> for chaining.</returns>
    public static IServiceCollection AddFeatureFlagApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services, nameof(services));
        services.AddScoped<IFeatureFlagService, FeatureFlagService>();
        services.AddScoped<IFeatureFlagCommandService, FeatureFlagCommandService>();
        return services;
    }
}
