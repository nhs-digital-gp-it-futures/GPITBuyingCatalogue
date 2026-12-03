using Microsoft.Playwright;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Admin;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Competitions;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Ordering;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.TestData;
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
