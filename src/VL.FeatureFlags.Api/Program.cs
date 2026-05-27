using System.Text.Json.Serialization;
using VL.FeatureFlags.Application.DependencyInjection;
using VL.FeatureFlags.Infrastructure.DependencyInjection;
using VL.FeatureFlags.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ── Application layer ────────────────────────────────────────────────────────
builder.Services.AddFeatureFlagApplication();

// ── Infrastructure layer ─────────────────────────────────────────────────────
// Switch to AddFeatureFlagInfrastructureInMemory() for tests or embedded use.
builder.Services.AddFeatureFlagInfrastructureJsonFile(options =>
{
    builder.Configuration.GetSection(JsonFileRepositoryOptions.SectionKey).Bind(options);

    // Fall back to a default path if not configured
    if (string.IsNullOrWhiteSpace(options.FilePath))
        options.FilePath = "feature-flags.json";
});

// ── ASP.NET Core ─────────────────────────────────────────────────────────────
builder.Services.AddControllers(options =>
{
    // Keep the "Async" suffix in action names so CreatedAtAction(nameof(GetByKeyAsync)) resolves correctly.
    options.SuppressAsyncSuffixInActionNames = false;
})
.AddJsonOptions(o =>
{
    // Accept enum values as strings (e.g. "Equals") or integers in JSON payloads.
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Make Program accessible to WebApplicationFactory in system tests
/// <summary>Marker type used by WebApplicationFactory to locate this assembly.</summary>
public partial class Program { }
