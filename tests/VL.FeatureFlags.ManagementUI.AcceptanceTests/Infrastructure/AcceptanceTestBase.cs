using Microsoft.Playwright;

namespace VL.FeatureFlags.ManagementUI.AcceptanceTests.Infrastructure;

/// <summary>
/// Base class for all Playwright acceptance tests.
/// Manages the browser, context, and page lifecycle for each test method
/// while sharing the single <see cref="TestServerFixture"/> across the collection.
/// </summary>
[Collection(TestCollections.AcceptanceTests)]
public abstract class AcceptanceTestBase : IAsyncLifetime
{
    private IPlaywright?   _playwright;
    private IBrowser?      _browser;
    private IBrowserContext? _context;

    /// <summary>Gets the base URL of the running test server.</summary>
    protected string BaseUrl => Fixture.BaseUrl;

    /// <summary>Gets the Playwright <see cref="IPage"/> for the current test.</summary>
    protected IPage Page { get; private set; } = null!;

    /// <summary>Gets the shared test server fixture.</summary>
    protected TestServerFixture Fixture { get; }

    /// <summary>Initialises a new acceptance test with the shared server fixture injected by xUnit.</summary>
    protected AcceptanceTestBase(TestServerFixture fixture)
    {
        Fixture = fixture;
    }

    /// <inheritdoc />
    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser    = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true,
            Args     = ["--no-sandbox", "--disable-dev-shm-usage"],
        });

        _context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = BaseUrl,
        });

        Page = await _context.NewPageAsync();
    }

    /// <inheritdoc />
    public async Task DisposeAsync()
    {
        if (_context is not null)   await _context.CloseAsync();
        if (_browser is not null)   await _browser.CloseAsync();
        _playwright?.Dispose();
    }

    // ── Convenience helpers ───────────────────────────────────────────────────────

    /// <summary>
    /// Seeds a feature flag via the REST API, bypassing the browser.
    /// Returns the created flag's JSON representation from the server.
    /// </summary>
    protected async Task SeedFlagAsync(string key, string description = "Test flag", bool isEnabled = true)
    {
        using var client = new HttpClient { BaseAddress = new Uri(BaseUrl) };
        var payload = new
        {
            key,
            description,
            defaultValue = false,
            isEnabled,
        };
        var json     = System.Text.Json.JsonSerializer.Serialize(payload);
        var content  = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await client.PostAsync("/api/flags", content);
        response.EnsureSuccessStatusCode();
    }

    /// <summary>Waits for and returns the first visible element matching <paramref name="selector"/>.</summary>
    protected async Task<ILocator> WaitForAsync(string selector)
    {
        var loc = Page.Locator(selector);
        await loc.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        return loc;
    }
}
