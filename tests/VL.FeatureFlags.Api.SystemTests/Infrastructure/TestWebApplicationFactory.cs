using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using VL.FeatureFlags.Application.DependencyInjection;
using VL.FeatureFlags.Domain.Aggregates;
using VL.FeatureFlags.Domain.Interfaces;
using VL.FeatureFlags.Domain.ValueObjects;
using VL.FeatureFlags.Infrastructure.DependencyInjection;

namespace VL.FeatureFlags.Api.SystemTests.Infrastructure;

/// <summary>
/// Bootstraps the API with an in-memory repository for system tests.
/// Exposes seed helpers so individual test classes can pre-populate flags.
/// </summary>
public sealed class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove any existing infrastructure registration
            var descriptors = services
                .Where(d => d.ServiceType == typeof(IFeatureFlagRepository))
                .ToList();
            foreach (var d in descriptors) services.Remove(d);

            // Use in-memory for all system tests
            services.AddFeatureFlagInfrastructureInMemory();
            // Re-register application layer (safe — idempotent)
            services.AddFeatureFlagApplication();
        });
    }

    /// <summary>
    /// Seeds the in-memory repository with the given flags so they are available during the test.
    /// </summary>
    public async Task SeedFlagsAsync(params FeatureFlag[] flags)
    {
        using var scope      = Services.CreateScope();
        var       repository = scope.ServiceProvider.GetRequiredService<IFeatureFlagRepository>();
        foreach (var flag in flags)
            await repository.SaveAsync(flag);
    }

    /// <summary>Creates a pre-configured <see cref="HttpClient"/> for JSON API calls.</summary>
    public HttpClient CreateJsonClient()
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Accept.Add(
            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        return client;
    }
}
