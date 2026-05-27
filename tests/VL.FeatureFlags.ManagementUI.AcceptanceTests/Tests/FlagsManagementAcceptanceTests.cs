using Microsoft.Playwright;
using VL.FeatureFlags.ManagementUI.AcceptanceTests.Infrastructure;

namespace VL.FeatureFlags.ManagementUI.AcceptanceTests.Tests;

/// <summary>
/// Acceptance tests for the core flag management workflow:
/// listing, creating, enabling/disabling, evaluating, and deleting flags.
/// Each test navigates through a real Chromium browser to the live test server.
/// </summary>
public sealed class FlagsManagementAcceptanceTests(TestServerFixture fixture)
    : AcceptanceTestBase(fixture)
{
    // ── List view ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task FlagsListPage_LoadsWithTitle()
    {
        await Page.GotoAsync("/flags");

        var heading = Page.GetByTestId("page-title");
        await Expect(heading).ToBeVisibleAsync();
        await Expect(heading).ToContainTextAsync("Feature Flags");
    }

    [Fact]
    public async Task FlagsListPage_WithSeededFlag_ShowsInTable()
    {
        await SeedFlagAsync("list-visible-flag", "Seeded for list test");

        await Page.GotoAsync("/flags");

        var table = Page.GetByTestId("flags-table");
        await Expect(table).ToBeVisibleAsync();
        await Expect(table.Locator("text=list-visible-flag")).ToBeVisibleAsync();
    }

    // ── Create flag ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateFlag_ValidData_NavigatesToDetailPage()
    {
        await Page.GotoAsync("/flags");

        // Open dialog
        await Page.GetByTestId("btn-create-flag").ClickAsync();

        // Vuetify v-text-field wraps the real <input>; use .Locator("input") to reach it
        await Page.GetByTestId("input-flag-key").Locator("input").FillAsync("acceptance-new-flag");
        await Page.GetByTestId("input-flag-description").Locator("input").FillAsync("Created by Playwright");

        // Submit
        await Page.GetByTestId("btn-submit-create").ClickAsync();

        // Should navigate to the detail page for the new flag
        await Page.WaitForURLAsync(url => url.Contains("acceptance-new-flag"),
            new PageWaitForURLOptions { Timeout = 10_000 });
        await Expect(Page.GetByTestId("flag-key-heading")).ToContainTextAsync("acceptance-new-flag");
    }

    [Fact]
    public async Task CreateFlag_InvalidKey_ShowsValidationError()
    {
        await Page.GotoAsync("/flags");
        await Page.GetByTestId("btn-create-flag").ClickAsync();

        // Enter an invalid key (uppercase is not allowed)
        await Page.GetByTestId("input-flag-key").Locator("input").FillAsync("INVALID_KEY");
        await Page.GetByTestId("btn-submit-create").ClickAsync();

        // Vuetify renders error messages inside .v-messages
        await Expect(Page.Locator(".v-messages").First).ToContainTextAsync("lowercase");
    }

    [Fact]
    public async Task CreateFlag_Cancel_ClosesDialog()
    {
        await Page.GotoAsync("/flags");
        await Page.GetByTestId("btn-create-flag").ClickAsync();

        // Dialog should be visible
        await Expect(Page.GetByTestId("input-flag-key")).ToBeVisibleAsync();

        await Page.GetByTestId("btn-cancel-create").ClickAsync();

        // Dialog should close
        await Expect(Page.GetByTestId("input-flag-key")).ToBeHiddenAsync();
    }

    // ── Flag detail ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task FlagDetail_ShowsKeyAndStatus()
    {
        await SeedFlagAsync("detail-test-flag", isEnabled: true);

        await Page.GotoAsync("/flags/detail-test-flag");

        // Wait for the page to load the flag from the API
        await Expect(Page.GetByTestId("flag-key-heading")).ToContainTextAsync("detail-test-flag");
        await Expect(Page.GetByTestId("status-badge-detail-test-flag")).ToContainTextAsync("Enabled");
    }

    // ── Enable / Disable ──────────────────────────────────────────────────────────

    [Fact]
    public async Task ToggleFlag_DisablesEnabledFlag()
    {
        await SeedFlagAsync("toggle-disable-flag", isEnabled: true);

        await Page.GotoAsync("/flags/toggle-disable-flag");

        // Wait for the flag detail to fully load before interacting
        await Expect(Page.GetByTestId("flag-key-heading")).ToContainTextAsync("toggle-disable-flag");

        var toggleBtn = Page.GetByTestId("btn-toggle-toggle-disable-flag");
        await Expect(toggleBtn).ToContainTextAsync("Disable");

        await toggleBtn.ClickAsync();

        // After toggle the badge should flip to Disabled
        await Expect(Page.GetByTestId("status-badge-toggle-disable-flag"))
            .ToContainTextAsync("Disabled", new LocatorAssertionsToContainTextOptions { Timeout = 8_000 });
    }

    [Fact]
    public async Task ToggleFlag_EnablesDisabledFlag()
    {
        await SeedFlagAsync("toggle-enable-flag", isEnabled: false);

        await Page.GotoAsync("/flags/toggle-enable-flag");

        // Wait for the flag detail to fully load before interacting
        await Expect(Page.GetByTestId("flag-key-heading")).ToContainTextAsync("toggle-enable-flag");

        var toggleBtn = Page.GetByTestId("btn-toggle-toggle-enable-flag");
        await Expect(toggleBtn).ToContainTextAsync("Enable");

        await toggleBtn.ClickAsync();

        await Expect(Page.GetByTestId("status-badge-toggle-enable-flag"))
            .ToContainTextAsync("Enabled", new LocatorAssertionsToContainTextOptions { Timeout = 8_000 });
    }

    // ── Evaluate ──────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Evaluate_EnabledFlag_ReturnsResultCard()
    {
        await SeedFlagAsync("eval-test-flag", isEnabled: true);

        await Page.GotoAsync("/flags/eval-test-flag");

        // Wait for page load
        await Expect(Page.GetByTestId("flag-key-heading")).ToContainTextAsync("eval-test-flag");

        await Page.GetByTestId("btn-evaluate").ClickAsync();

        // eval-result-card appears after the API call completes
        await Expect(Page.GetByTestId("eval-result-card"))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = 8_000 });
    }

    // ── Delete flag ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteFlag_RemovesFromList()
    {
        await SeedFlagAsync("delete-me-flag", "Will be deleted");

        await Page.GotoAsync("/flags");

        // Confirm it's in the list first
        await Expect(Page.Locator("text=delete-me-flag")).ToBeVisibleAsync();

        // Click the inline delete button
        await Page.GetByTestId("btn-delete-delete-me-flag").ClickAsync();

        // Confirm deletion in the dialog
        await Page.GetByTestId("btn-confirm-delete").ClickAsync();

        // Row should disappear
        await Expect(Page.Locator("text=delete-me-flag"))
            .ToBeHiddenAsync(new LocatorAssertionsToBeHiddenOptions { Timeout = 8_000 });
    }

    [Fact]
    public async Task DeleteFlag_FromDetailPage_NavigatesBackToList()
    {
        await SeedFlagAsync("delete-from-detail-flag");

        await Page.GotoAsync("/flags/delete-from-detail-flag");

        // Wait for page load
        await Expect(Page.GetByTestId("flag-key-heading")).ToContainTextAsync("delete-from-detail-flag");

        await Page.GetByTestId("btn-delete-flag").ClickAsync();

        // Confirmation dialog appears
        await Expect(Page.Locator("text=This cannot be undone")).ToBeVisibleAsync();

        // Click the confirm Delete button (uses its dedicated test ID)
        await Page.GetByTestId("btn-confirm-delete-flag").ClickAsync();

        // Should navigate back to /flags
        await Page.WaitForURLAsync(url => url.EndsWith("/flags"),
            new PageWaitForURLOptions { Timeout = 10_000 });
        await Expect(Page.GetByTestId("page-title")).ToContainTextAsync("Feature Flags");
    }

    // ── Private helpers ───────────────────────────────────────────────────────────

    private static ILocatorAssertions Expect(ILocator locator) =>
        Microsoft.Playwright.Assertions.Expect(locator);
}
