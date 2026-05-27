using Microsoft.Playwright;
using VL.FeatureFlags.ManagementUI.AcceptanceTests.Infrastructure;

namespace VL.FeatureFlags.ManagementUI.AcceptanceTests.Tests;

/// <summary>
/// Acceptance tests for flag targeting-rule management:
/// adding attribute rules, percentage rollout rules, and deleting rules.
/// </summary>
public sealed class FlagRulesAcceptanceTests(TestServerFixture fixture)
    : AcceptanceTestBase(fixture)
{
    // ── Rules table ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task RulesTable_NoRules_ShowsEmptyMessage()
    {
        await SeedFlagAsync("rules-empty-flag");

        await Page.GotoAsync("/flags/rules-empty-flag");

        // Wait for flag detail to load
        await Expect(Page.GetByTestId("flag-key-heading")).ToContainTextAsync("rules-empty-flag");

        var table = Page.GetByTestId("rules-table");
        await Expect(table).ToBeVisibleAsync();
        await Expect(table.Locator("text=No targeting rules")).ToBeVisibleAsync();
    }

    // ── Add attribute rule ────────────────────────────────────────────────────────

    [Fact]
    public async Task AddAttributeRule_ValidData_AppearsInTable()
    {
        await SeedFlagAsync("attr-rule-flag");

        await Page.GotoAsync("/flags/attr-rule-flag");

        // Wait for flag detail to load
        await Expect(Page.GetByTestId("flag-key-heading")).ToContainTextAsync("attr-rule-flag");

        // Open dialog
        await Page.GetByTestId("btn-add-rule").ClickAsync();

        // Condition type defaults to Attribute
        // Vuetify v-text-field wraps the real <input>; use .Locator("input")
        await Page.GetByTestId("input-attribute-name").Locator("input").FillAsync("country");
        await Page.GetByTestId("input-attribute-value").Locator("input").FillAsync("US");

        await Page.GetByTestId("btn-submit-rule").ClickAsync();

        // Rule row should appear in the table
        var table = Page.GetByTestId("rules-table");
        await Expect(table.Locator("text=country"))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = 8_000 });
    }

    // ── Add percentage rollout rule ───────────────────────────────────────────────

    [Fact]
    public async Task AddPercentageRolloutRule_AppearsInTable()
    {
        await SeedFlagAsync("pct-rule-flag");

        await Page.GotoAsync("/flags/pct-rule-flag");

        // Wait for flag detail to load
        await Expect(Page.GetByTestId("flag-key-heading")).ToContainTextAsync("pct-rule-flag");

        await Page.GetByTestId("btn-add-rule").ClickAsync();

        // Switch condition type to PercentageRollout
        await Page.GetByTestId("select-condition-type").ClickAsync();
        await Page.Locator(".v-list-item")
            .Filter(new LocatorFilterOptions { HasText = "Percentage rollout" })
            .ClickAsync();

        // Slider should now be visible
        await Expect(Page.GetByTestId("slider-percentage")).ToBeVisibleAsync();

        await Page.GetByTestId("btn-submit-rule").ClickAsync();

        var table = Page.GetByTestId("rules-table");
        await Expect(table.Locator("text=Rollout"))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = 8_000 });
    }

    // ── Cancel add rule ───────────────────────────────────────────────────────────

    [Fact]
    public async Task AddRuleDialog_Cancel_ClosesWithoutAdding()
    {
        await SeedFlagAsync("cancel-rule-flag");

        await Page.GotoAsync("/flags/cancel-rule-flag");

        // Wait for flag detail to load
        await Expect(Page.GetByTestId("flag-key-heading")).ToContainTextAsync("cancel-rule-flag");

        await Page.GetByTestId("btn-add-rule").ClickAsync();
        await Page.GetByTestId("btn-cancel-rule").ClickAsync();

        // Dialog should close
        await Expect(Page.GetByTestId("btn-cancel-rule")).ToBeHiddenAsync();

        // No rule rows should exist (the no-data text should still be there)
        await Expect(Page.GetByTestId("rules-table").Locator("text=No targeting rules"))
            .ToBeVisibleAsync();
    }

    // ── Delete rule ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteRule_RemovesRuleFromTable()
    {
        // Seed a flag, then add a rule via the API
        await SeedFlagAsync("delete-rule-flag");
        var ruleId = await AddRuleViaApiAsync("delete-rule-flag");

        await Page.GotoAsync("/flags/delete-rule-flag");

        // Wait for flag detail to load
        await Expect(Page.GetByTestId("flag-key-heading")).ToContainTextAsync("delete-rule-flag");

        // Confirm the rule row is present
        var deleteBtn = Page.GetByTestId($"btn-delete-rule-{ruleId}");
        await Expect(deleteBtn).ToBeVisibleAsync();

        await deleteBtn.ClickAsync();

        // Row should disappear after deletion
        await Expect(deleteBtn)
            .ToBeHiddenAsync(new LocatorAssertionsToBeHiddenOptions { Timeout = 8_000 });
    }

    // ── Helpers ───────────────────────────────────────────────────────────────────

    /// <summary>
    /// Adds a simple attribute rule to a flag via the REST API and returns the new rule's ID.
    /// </summary>
    private async Task<string> AddRuleViaApiAsync(string flagKey)
    {
        using var client = new HttpClient { BaseAddress = new Uri(BaseUrl) };

        var rule = new
        {
            priority       = 0,
            description    = "Seeded rule",
            conditionType  = "attribute",
            attributeName  = "env",
            @operator      = "Equals",
            attributeValue = "test",
            percentage     = 0,
            returnValue    = true,
        };

        var json     = System.Text.Json.JsonSerializer.Serialize(rule);
        var content  = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await client.PostAsync($"/api/flags/{flagKey}/rules", content);
        response.EnsureSuccessStatusCode();

        var body       = await response.Content.ReadAsStringAsync();
        var doc        = System.Text.Json.JsonDocument.Parse(body);
        var rulesArray = doc.RootElement.GetProperty("rules");
        var lastRule   = rulesArray.EnumerateArray().Last();
        return lastRule.GetProperty("id").GetString()!;
    }

    private static ILocatorAssertions Expect(ILocator locator) =>
        Microsoft.Playwright.Assertions.Expect(locator);
}
