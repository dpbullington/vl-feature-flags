using System.Text.Json.Serialization;
using VL.FeatureFlags.Api.Controllers;
using VL.FeatureFlags.Application.DependencyInjection;
using VL.FeatureFlags.Infrastructure.DependencyInjection;
using VL.FeatureFlags.Infrastructure.Repositories;

// ─────────────────────────────────────────────────────────────────────────────
// VL Feature Flags – Management UI host
//
// Serves the Vue.js SPA (from wwwroot/) AND exposes the full REST API on the
// same origin, so the browser never crosses origins in any deployment topology.
//
// Portability:
//   • Traditional IIS  – publish with `dotnet publish`, point IIS at the output.
//   • Kestrel + nginx  – `dotnet run` behind an nginx reverse proxy.
//   • AWS Lambda       – add Amazon.Lambda.AspNetCoreServer.Hosting adapter.
//   • Azure Functions  – add Microsoft.Azure.Functions.Worker adapter.
// ─────────────────────────────────────────────────────────────────────────────

var builder = WebApplication.CreateBuilder(args);

// ── Infrastructure (configurable storage mode) ────────────────────────────────
var storageMode = builder.Configuration["FeatureFlags:StorageMode"] ?? "InMemory";

if (storageMode.Equals("JsonFile", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddFeatureFlagInfrastructureJsonFile(opts =>
        builder.Configuration.GetSection(JsonFileRepositoryOptions.SectionKey).Bind(opts));
}
else
{
    builder.Services.AddFeatureFlagInfrastructureInMemory();
}

// ── Application services ──────────────────────────────────────────────────────
builder.Services.AddFeatureFlagApplication();

// ── Controllers – reused from VL.FeatureFlags.Api via AddApplicationPart ──────
// This registers all [ApiController] classes from the Api assembly without
// re-executing that project's Program entry point.
builder.Services.AddControllers(options =>
{
    options.SuppressAsyncSuffixInActionNames = false;
})
.AddJsonOptions(o =>
{
    // Accept enum values as strings (e.g. "Equals") or integers in JSON payloads.
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
})
.AddApplicationPart(typeof(EvaluationController).Assembly);

// ── CORS ──────────────────────────────────────────────────────────────────────
builder.Services.AddCors(opts =>
    opts.AddDefaultPolicy(p =>
    {
        var origins = builder.Configuration
            .GetSection("FeatureFlags:AllowedOrigins")
            .Get<string[]>();

        if (origins is { Length: > 0 })
            p.WithOrigins(origins).AllowAnyMethod().AllowAnyHeader();
        else
            p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    }));

// ── OpenAPI ───────────────────────────────────────────────────────────────────
builder.Services.AddOpenApi();

var app = builder.Build();

// ── Middleware ────────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors();
app.UseHttpsRedirection();

// REST API
app.MapControllers();

// SPA static files (production build from ClientApp/dist → wwwroot/)
app.UseDefaultFiles();
app.UseStaticFiles();

// SPA fallback – any unmatched route returns index.html (Vue Router handles it)
app.MapFallbackToFile("index.html");

app.Run();

/// <summary>
/// Entry-point marker accessible to WebApplicationFactory and acceptance-test infrastructure.
/// </summary>
public partial class ManagementUiProgram { }
