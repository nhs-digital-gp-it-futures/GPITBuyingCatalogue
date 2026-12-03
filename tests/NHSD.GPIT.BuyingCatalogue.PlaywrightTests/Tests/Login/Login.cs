using System.Reflection;
using Microsoft.Playwright;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Infrastructure;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.TestData.Builders;
using Xunit.Abstractions;
using static Microsoft.Playwright.Assertions;

namespace NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Tests.Login;

public class LoginTests : BaseTest
{
    private IFrameLocator RecaptchaFrame => Page.FrameLocator("iframe[title='reCAPTCHA']");
    private ILocator RecaptchaCheckbox => RecaptchaFrame.Locator("#recaptcha-anchor");
    private ILocator OrganisationInput => Page.Locator("input[role='combobox']:visible");
    private ILocator SuggestionsList => Page.Locator("ul[role='listbox']:visible");

    public LoginTests(TestServerFixture fixture, ITestOutputHelper output)
        : base(fixture, output)
    {
    }

    [Fact]
    public async Task AdminCreateNewUser()
    {
        //await orderPages.LoginAsync();
        await Page.GotoAsync(Fixture.BaseUrl);

        await Page.GetByRole(AriaRole.Link, new() { Name = "Log in" }).ClickAsync();

        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        Assert.Contains("login", Page.Url.ToLower());

        await Page.GetByLabel("Email").FillAsync("bobsmith@email.com");
        await Page.GetByLabel("Password").FillAsync("Pass123$");
        await CompleteRecaptchaAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Buying Catalogue admin" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Link, new() { Name = "Manage all users" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Manage users" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Link, new() { Name = "Add a new user" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Add user" }).IsVisibleAsync());
        await SelectOrganisationAsync("NHS HUMBER AND NORTH YORKSHIRE INTEGRATED CARE BOARD");
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "First name" }).FillAsync("first name");
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Last name" }).FillAsync("last name");
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email address" }).FillAsync("firstname_lastname@nhs.net");
        await Page.GetByRole(AriaRole.Radio, new() { Name = "Buyer" }).CheckAsync();
        await Page.GetByRole(AriaRole.Radio, new() { Name = "Active", Exact = true }).CheckAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Save and continue" }).ClickAsync();
    }

    //Accessability tests
    //25448 - Catalogue Solutions - Missing form labels - Accessibility

    [Fact]
    public async Task SupplierIntegrationsMissingFormLabel()
    {
        await Page.GotoAsync(Fixture.BaseUrl);

        await Page.GetByRole(AriaRole.Link, new() { Name = "Log in" }).ClickAsync();

        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        Assert.Contains("login", Page.Url.ToLower());

        await Page.GetByLabel("Email").FillAsync("bobsmith@email.com");
        await Page.GetByLabel("Password").FillAsync("Pass123$");
        await CompleteRecaptchaAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Buying Catalogue admin" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Link, new() { Name = "Manage catalogue solutions" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Manage catalogue solutions" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Row, new() { Name = "AccuRx" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "AccuRx" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Row, new() { Name = "Interoperability" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Interoperability" }).IsVisibleAsync());
        //Run accessibility scan
    }

    //24471 - Interoperability solutions page - Accessibility

    [Fact]
    public async Task InteroperabilitySolutionPageHeadingChange()
    {
        //await orderPages.LoginAsync();
        await Page.GotoAsync(Fixture.BaseUrl);

        await Page.GetByRole(AriaRole.Link, new() { Name = "Catalogue solutions", Exact = true }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Catalogue solutions", Level = 1 })).ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Link, new() { Name = "AccuRx", Exact = true }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Summary" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Link, new() { Name = "Interoperability", Exact = true }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Interoperability" }).IsVisibleAsync());
        //The "NHS assured integrations" heading is changed from an H3 element to an H2 element.
        //The "Supplier asserted integrations" heading is changed from an H3 element to an H2 element.
    }

    //25516 - Catalogue Solutions - Associated services (Accessibility)

    [Fact]
    public async Task CatalogueSolutionsManageAssociatedServicePage()
    {
        await Page.GotoAsync(Fixture.BaseUrl);

        await Page.GetByRole(AriaRole.Link, new() { Name = "Log in" }).ClickAsync();

        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        Assert.Contains("login", Page.Url.ToLower());

        await Page.GetByLabel("Email").FillAsync("bobsmith@email.com");
        await Page.GetByLabel("Password").FillAsync("Pass123$");
        await CompleteRecaptchaAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Buying Catalogue admin" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Link, new() { Name = "Manage catalogue solutions" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Manage catalogue solutions" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Row, new() { Name = "AccuRx" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "AccuRx" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Row, new() { Name = "Associated Services" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Associated services" }).IsVisibleAsync());
        // Catalogue solutions - Associated services - Fieldset missing legend
        // Catalogue solutions - Associated services - Empty form label
    }

    //25445 - Catalogue Solutions Page 
    [Fact]
    public async Task ManageSolutionPageMissingLegend()
    {
        await Page.GotoAsync(Fixture.BaseUrl);

        await Page.GetByRole(AriaRole.Link, new() { Name = "Log in" }).ClickAsync();

        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        Assert.Contains("login", Page.Url.ToLower());

        await Page.GetByLabel("Email").FillAsync("bobsmith@email.com");
        await Page.GetByLabel("Password").FillAsync("Pass123$");
        await CompleteRecaptchaAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Buying Catalogue admin" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Link, new() { Name = "Manage catalogue solutions" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Manage catalogue solutions" }).IsVisibleAsync());

        await Page.Locator("summary").Filter(new() { HasText = "Filter catalogue solutions" }).ClickAsync();
        // Manage Catalogue Solutions Page — Missing legend from Fieldset

        await Page.GetByRole(AriaRole.Row, new() { Name = "AccuRx" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "AccuRx" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Row, new() { Name = "Hosting type" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Hosting type" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Link, new() { Name = "Add a hosting type" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Add a hosting type" }).IsVisibleAsync());
        // Catalogue Solutions Page - Add a hosting type - Missing legend from Fieldset

        await Page.GetByRole(AriaRole.Link, new() { Name = "Go back" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Hosting type" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Row, new() { Name = "Public cloud" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Public cloud hosting" }).IsVisibleAsync());
        //Catalogue solutions page - Public cloud hosting - Missing legend

        await Page.GetByRole(AriaRole.Link, new() { Name = "Catalogue solutions", Exact = true }).ClickAsync();
        await Page.GetByRole(AriaRole.Row, new() { Name = "AccuRx" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "AccuRx" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Row, new() { Name = "List price" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "List price" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Link, new() { Name = "Add a list price" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "List price type" }).IsVisibleAsync());
        //Catalogue solutions page - List price type -Missing legend
    }

    //25491 - Catalogue Solutions Page - Skipped Heading Level - Accessibility
    [Fact]
    public async Task ManageSolutionPageHeadingLevelSkipped()
    {
        await Page.GotoAsync(Fixture.BaseUrl);

        await Page.GetByRole(AriaRole.Link, new() { Name = "Log in" }).ClickAsync();

        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        Assert.Contains("login", Page.Url.ToLower());

        await Page.GetByLabel("Email").FillAsync("bobsmith@email.com");
        await Page.GetByLabel("Password").FillAsync("Pass123$");
        await CompleteRecaptchaAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Buying Catalogue admin" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Link, new() { Name = "Manage catalogue solutions" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Manage catalogue solutions" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Row, new() { Name = "AccuRx" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "AccuRx" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Row, new() { Name = "List price" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "List price" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Link, new() { Name = "Add a list price" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "List price type" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Radio, new() { Name = "Flat price" }).CheckAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Save and continue" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Add a flat list price" }).IsVisibleAsync());
        //Catalogue solutions - List price type - add a flat list price - Change header level - skipped heading level

        await Page.GetByRole(AriaRole.Link, new() { Name = "Catalogue solutions", Exact = true }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Manage catalogue solutions" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Row, new() { Name = "AccuRx" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "AccuRx" }).IsVisibleAsync());

        await Page.GetByRole(AriaRole.Row, new() { Name = "List price" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "List price" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Link, new() { Name = "Add a list price" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "List price type" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Radio, new() { Name = "Tiered price" }).CheckAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Save and continue" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Add a tiered list price" }).IsVisibleAsync());
        //Catalogue solutions - List price - edit a flat list price - Change header level

        await Page.GetByRole(AriaRole.Link, new() { Name = "Catalogue solutions", Exact = true }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Manage catalogue solutions" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Row, new() { Name = "AccuRx" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "AccuRx" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Row, new() { Name = "List price" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "List price" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Link, new() { Name = "Edit price" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Edit a flat list price" }).IsVisibleAsync());
        //Catalogue solutions - List price - edit a flat list price - Change header level

        await Page.GetByRole(AriaRole.Link, new() { Name = "Catalogue solutions", Exact = true }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Manage catalogue solutions" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Row, new() { Name = "AccuRx" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "AccuRx" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Row, new() { Name = "Standards" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        //Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Standards" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Row, new() { Name = "Business Continuity & Disaster Recovery" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        //await Page.GetByRole(AriaRole.Link, new() { Name = "Business Continuity & Disaster Recovery" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Business Continuity & Disaster Recovery status" }).IsVisibleAsync());
        //Catalogue solutions - Standard details - Change header level

        await Page.GetByRole(AriaRole.Link, new() { Name = "Catalogue solutions", Exact = true }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Manage catalogue solutions" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Row, new() { Name = "AccuRx" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "AccuRx" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Row, new() { Name = "Service Level Agreement" }).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Service Level Agreement" }).IsVisibleAsync());
        // Catalogue solutions - Service level agreement - Change header level

        await Page.GetByRole(AriaRole.Link, new() { Name = "Add availability times" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Service availability times" }).IsVisibleAsync());
        //Catalogue solutions - Service level agreement - Service availability times - Change header level

        await Page.GetByRole(AriaRole.Link, new() { Name = "Go back" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Service Level Agreement" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Link, new() { Name = "Add contact details" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Support contact details" }).IsVisibleAsync());
        // Catalogue solutions - Service level agreement - Support contact details - Change header level

        await Page.GetByRole(AriaRole.Link, new() { Name = "Go back" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Service Level Agreement" }).IsVisibleAsync());
        await Page.GetByRole(AriaRole.Link, new() { Name = "Add service levels" }).ClickAsync();
        Assert.True(await Page.GetByRole(AriaRole.Heading, new() { Name = "Service levels" }).IsVisibleAsync());
        //Catalogue solutions - Service level agreement - Service levels - Change header level
    }

    private async Task CompleteRecaptchaAsync()
    {
        await RecaptchaCheckbox.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await RecaptchaCheckbox.ClickAsync();

        // Wait for the checkbox to be checked before continuing
        await Page.FrameLocator("iframe[title='reCAPTCHA']")
            .Locator("#recaptcha-anchor[aria-checked='true']")
            .WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
    }

    private async Task SelectOrganisationAsync(string organisationName)
    {
        await OrganisationInput.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await OrganisationInput.ClickAsync();
        await OrganisationInput.FillAsync(string.Empty);
        await OrganisationInput.PressSequentiallyAsync(organisationName);

        await SuggestionsList.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await SuggestionsList.GetByText(organisationName, new() { Exact = true }).ClickAsync();
    }
}
