using Microsoft.Playwright;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Admin;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Competitions;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Ordering;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.TestData;
using static Microsoft.Playwright.Assertions;
using Xunit.Abstractions;

namespace NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Infrastructure;

/// <summary>
/// Base class for Playwright UI tests.
/// Handles browser, context, page creation, and shared ordering page setup.
/// </summary>
[Collection("Playwright")]
public abstract class BaseTest : IAsyncLifetime
{
    protected readonly TestServerFixture Fixture;
    protected readonly ITestOutputHelper Output;
    protected IPage Page = null!;
    protected OrderingPages OrderPages = null!;
    protected AdminPages AdminPages = null!;
    protected CompetitionPages CompetitionPages = null!;

    private readonly TestSettings _settings;
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IBrowserContext _context = null!;
    private string _testName = string.Empty;

    protected BaseTest(TestServerFixture fixture, ITestOutputHelper output)
    {
        Fixture = fixture;
        Output = output;
        _settings = TestSettings.FromEnvironment();
    }

    public async Task InitializeAsync()
    {
        _testName = $"{GetType().Name}_{DateTime.UtcNow:yyyyMMdd_HHmmss}";
        _playwright = await Playwright.CreateAsync();
        _browser = await CreateBrowserAsync();
        _context = await CreateContextAsync();

        Page = await _context.NewPageAsync();

        OrderPages = new OrderingPages(Page, Output, Fixture.BaseUrl, new OrderTestData());
        AdminPages = new AdminPages(Page, Output, Fixture.BaseUrl, new AdminTestData());
        CompetitionPages = new CompetitionPages(Page, Output, Fixture.BaseUrl, new CompetitionTestData());

        Output.WriteLine($"Test started: {_testName}");
    }

    public async Task DisposeAsync()
    {
        await _context.DisposeAsync();
        await _browser.DisposeAsync();
        _playwright.Dispose();
    }

    // Scans the current page for accessibility issues, reports the results
    protected async Task AssertNoBlockingAccessibilityViolationsAsync(string pageName)
    {
        var result = await new AccessibilityScanner(Page).ScanAsync();

        AccessibilityReporter.Report(result, Output, pageName);

        var blocking = result.Violations
            .Where(v => v.Impact == "critical" || v.Impact == "serious")
            .ToList();

        Assert.True(
            blocking.Count == 0,
            $"{pageName} has {blocking.Count} critical or serious accessibility violations. See test output for detail.");
    }

    // Asserts no heading level is skipped on the current page
    protected async Task AssertHeadingLevelsNotSkippedAsync()
    {
        var headings = await Page.Locator("h1, h2, h3, h4, h5, h6").AllAsync();
        var previousLevel = 0;

        foreach (var heading in headings)
        {
            var tagName = await heading.EvaluateAsync<string>("el => el.tagName");
            var currentLevel = int.Parse(tagName[1].ToString());

            if (previousLevel > 0)
            {
                Assert.True(
                    currentLevel <= previousLevel + 1,
                    $"Accessibility: Heading hierarchy skips from h{previousLevel} to h{currentLevel} " +
                    "(WAVE skipped heading alert; related to WCAG 1.3.1).");
            }

            previousLevel = currentLevel;
        }
    }

    // Asserts the first fieldset on the current page has a non-empty legend.
    protected async Task AssertFirstFieldsetHasLegendAsync()
    {
        var fieldset = Page.Locator("fieldset").First;
        await Expect(fieldset).ToBeVisibleAsync();

        var legendCount = await fieldset.Locator("legend").CountAsync();
        Assert.True(legendCount > 0,
            "Fieldset has no legend (WAVE: fieldset missing legend, WCAG 1.3.1).");
    }

    // Asserts no form label on the current page is present but empty.
    protected async Task AssertNoEmptyFormLabelsAsync()
    {
        var labels = await Page.Locator("label").AllAsync();

        foreach (var label in labels)
        {
            var text = await label.TextContentAsync();
            Assert.False(
                string.IsNullOrWhiteSpace(text),
                "A form label is present but empty (WAVE: empty form label, WCAG 1.3.1 / 3.3.2).");
        }
    }

    // Asserts no redundant link
    protected async Task AssertNoRedundantLinksAsync()
    {
        var duplicated = await Page.EvaluateAsync<string[]>(@"() => {
        const links = Array.from(document.querySelectorAll('a[href]'));
        const hits = [];
        for (let i = 0; i < links.length - 1; i++) {
            if (links[i].href && links[i].href === links[i + 1].href) {
                hits.push(links[i].href);
            }
        }
        return hits;
            }");

        Assert.True(duplicated.Length == 0,
            $"WAVE: redundant link" +
            $"Duplicated: {string.Join(", ", duplicated)}");
    }

    // Asserts layout table
    protected async Task AssertNoLayoutTablesAsync()
    {
        var tables = await Page.Locator("table").AllAsync();

        foreach (var table in tables)
        {
            var headerCount = await table.Locator("th").CountAsync();
            Assert.True(headerCount > 0,
                "WAVE: layout table");
        }
    }

    // Asserts a heading with the given text is at the expected level (e.g. 2 for h2).
    protected async Task AssertHeadingLevelAsync(string headingText, int expectedLevel)
    {
        var heading = Page.GetByRole(AriaRole.Heading, new() { Name = headingText, Level = expectedLevel });
        await Expect(heading).ToBeVisibleAsync();
    }

    private async Task<IBrowser> CreateBrowserAsync() =>
        await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = _settings.Headless
        });

    private async Task<IBrowserContext> CreateContextAsync() =>
        await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            IgnoreHTTPSErrors = _settings.IgnoreHttpsErrors
        });
}
