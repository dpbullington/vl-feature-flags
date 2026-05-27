using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using VL.FeatureFlags.Api.Controllers;
using VL.FeatureFlags.Application.DependencyInjection;
using VL.FeatureFlags.Infrastructure.DependencyInjection;

namespace VL.FeatureFlags.ManagementUI.AcceptanceTests.Infrastructure;

/// <summary>
/// Spins up a real Kestrel server on a random port using the ManagementUI
/// application configuration backed by in-memory storage.
/// Playwright (running a real browser process) connects to this server's URL.
/// Implements <see cref="IAsyncLifetime"/> so xUnit manages the lifetime
/// automatically when used as a collection fixture.
/// </summary>
public sealed class TestServerFixture : IAsyncLifetime
{
    private WebApplication? _app;

    /// <summary>Gets the base URL of the running test server (e.g. http://127.0.0.1:54321).</summary>
    public string BaseUrl { get; private set; } = string.Empty;

    /// <summary>Gets the DI service provider of the running server (useful for data seeding).</summary>
    public IServiceProvider Services => _app!.Services;

    /// <inheritdoc />
    public async Task InitializeAsync()
    {
        // Ensure Playwright's Chromium browser is installed before any test runs.
        // This call is idempotent — it exits immediately if the browser is current.
        Microsoft.Playwright.Program.Main(["install", "chromium"]);

        var webRootPath = ResolveWwwRoot();

        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            WebRootPath      = webRootPath,
            EnvironmentName  = "Testing",
        });

        // Bind Kestrel to a random available port on loopback only.
        builder.WebHost.UseUrls("http://127.0.0.1:0");

        // ── Services ─────────────────────────────────────────────────────────────
        builder.Services.AddFeatureFlagInfrastructureInMemory();
        builder.Services.AddFeatureFlagApplication();
        builder.Services.AddControllers(options =>
            {
                options.SuppressAsyncSuffixInActionNames = false;
            })
            .AddJsonOptions(o =>
            {
                o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            })
            .AddApplicationPart(typeof(EvaluationController).Assembly);

        // ── Middleware pipeline ───────────────────────────────────────────────────
        _app = builder.Build();
        _app.MapControllers();
        _app.UseDefaultFiles();
        _app.UseStaticFiles();
        _app.MapFallbackToFile("index.html");

        await _app.StartAsync();

        // Resolve the actual bound address after startup.
        var server    = _app.Services.GetRequiredService<IServer>();
        var addresses = server.Features.Get<IServerAddressesFeature>()!.Addresses;
        BaseUrl = addresses.First().TrimEnd('/');
    }

    /// <inheritdoc />
    public async Task DisposeAsync()
    {
        if (_app is not null)
            await _app.StopAsync();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────────

    /// <summary>
    /// Finds the <c>wwwroot</c> directory produced by <c>npm run build</c>.
    /// Works whether tests are run from the repo root, bin/Debug, or a CI agent.
    /// </summary>
    private static string ResolveWwwRoot()
    {
        // Walk up from the test assembly location until we find the .slnx file,
        // then resolve the known relative path to wwwroot.
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !dir.GetFiles("*.slnx").Any())
            dir = dir.Parent;

        if (dir is null)
            throw new InvalidOperationException(
                "Cannot locate solution root (no *.slnx found). " +
                "Ensure the solution file is present and tests are run from within the repo.");

        var wwwRoot = Path.Combine(
            dir.FullName,
            "src", "VL.FeatureFlags.ManagementUI", "wwwroot");

        if (!Directory.Exists(wwwRoot))
            throw new InvalidOperationException(
                $"wwwroot not found at '{wwwRoot}'. " +
                "Run 'npm run build' inside ClientApp/ before running acceptance tests.");

        return wwwRoot;
    }
}
