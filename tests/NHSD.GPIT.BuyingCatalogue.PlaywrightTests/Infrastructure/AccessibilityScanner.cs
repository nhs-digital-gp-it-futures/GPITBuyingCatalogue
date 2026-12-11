using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;

namespace NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Infrastructure;

public class AccessibilityScanner
{
    private readonly IPage _page;

    public AccessibilityScanner(IPage page) => _page = page;

    public async Task<AxeResult> ScanAsync()
    {
        var options = new AxeRunOptions
        {
            RunOnly = new RunOnlyOptions
            {
                Type = "tag",
                Values = new List<string>
                {
                    "wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"
                }
            }
        };

        return await _page.RunAxe(options);
    }
}
