using Microsoft.Playwright;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Infrastructure;
using Xunit.Abstractions;

namespace NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Tests.Accessibility;

[Collection("Playwright")]
public class AccessibilityTests : BaseTest
{
    private const string SolutionName = "Emis Web GP";
    private const string AdminSolutionName = "AccuRx";

    public AccessibilityTests(TestServerFixture fixture, ITestOutputHelper output)
        : base(fixture, output) { }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task LoginPage_AccessibilityScan()
    {
        await OrderPages.Login.NavigateAsync(Fixture.BaseUrl);
        await AssertNoBlockingAccessibilityViolationsAsync("Login page");
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task OrderTypePage_AccessibilityScan()
    {
        await OrderPages.LoginAsync();
        await OrderPages.GoToOrderTypePageAsync();
        await AssertNoBlockingAccessibilityViolationsAsync("What do you want to order? (order type page)");
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task UploadServiceRecipientsPage_AccessibilityScan()
    {
        await OrderPages.GoToUploadServiceRecipientsPageAsync(SolutionName);
        await AssertNoBlockingAccessibilityViolationsAsync("Upload service recipients page");
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task AddServiceRecipientsPage_AccessibilityScan()
    {
        await OrderPages.GoToAddServiceRecipientsPageAsync();
        await AssertNoBlockingAccessibilityViolationsAsync("Add service recipients page");
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task ReviewPlannedDeliveryDatesPage_AccessibilityScan()
    {
        await OrderPages.GoToReviewPlannedDeliveryDatesPageAsync(SolutionName);
        await AssertNoBlockingAccessibilityViolationsAsync("Review planned delivery dates page");
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task ConfirmQuantitiesPage_AccessibilityScan()
    {
        await OrderPages.GoToConfirmQuantitiesPageAsync(SolutionName);
        await AssertNoBlockingAccessibilityViolationsAsync("Confirm quantities page");
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task DeclarationPage_HasPageTitle()
    {
        await OrderPages.GoToDeclarationPageAsync(SolutionName);
        await OrderPages.Declaration.AssertPageHasTitleAsync();
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task OrderCompletedPage_HasPageTitle()
    {
        await OrderPages.GoToOrderCompletedPageAsync(SolutionName);
        await OrderPages.ReviewOrder.AssertPageHasTitleAsync();
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task OrderTypePage_RadioGroupHasLegend()
    {
        await OrderPages.LoginAsync();
        await OrderPages.GoToOrderTypePageAsync();
        await OrderPages.OrderType.AssertRadioGroupHasLegendAsync();
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task ServiceRecipientsOptionPage_RadioGroupHasLegend()
    {
        await OrderPages.GoToServiceRecipientsOptionPageAsync();
        await OrderPages.ServiceRecipients.AssertRadioGroupHasLegendAsync();
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task DeclarationPage_FieldsetHasLegend()
    {
        await OrderPages.GoToDeclarationPageAsync(SolutionName);
        await OrderPages.Declaration.AssertFieldsetHasLegendAsync();
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task CatalogueSolutionsPage_HeadingLevelsNotSkipped()
    {
        await OrderPages.GoToCatalogueSolutionsPageAsync();
        await OrderPages.CatalogueSolutions.AssertHeadingLevelsNotSkippedAsync();
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task CatalogueSolutionsPage_SearchLabelIsAssociated()
    {
        await OrderPages.GoToCatalogueSolutionsPageAsync();
        await OrderPages.CatalogueSolutions.AssertSearchLabelIsAssociatedAsync();
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task SolutionSummaryPage_BackToTopLinkRemoved()
    {
        await OrderPages.GoToSolutionSummaryPageAsync("AccuRx");
        await OrderPages.SolutionSummary.AssertBackToTopLinkNotPresentAsync();
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task QuantityOfCatalogueSolutionPage_HeadingLevelsNotSkipped()
    {
        await OrderPages.GoToQuantityOfCatalogueSolutionPageAsync(SolutionName);
        await OrderPages.Quantity.AssertHeadingLevelsNotSkippedAsync();
    }

    //Admin side

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task ManageSolution_HeadingLevelsNotSkipped()
    {
        await AdminPages.LoginAsAdminAsync();

        await AdminPages.GoToAddFlatListPriceAsync(AdminSolutionName);
        await AssertHeadingLevelsNotSkippedAsync();

        await AdminPages.GoToAddTieredListPriceAsync(AdminSolutionName);
        await AssertHeadingLevelsNotSkippedAsync();

        await AdminPages.GoToEditFlatListPriceAsync(AdminSolutionName);
        await AssertHeadingLevelsNotSkippedAsync();

        await AdminPages.GoToStandardDetailsAsync(AdminSolutionName);
        await AssertHeadingLevelsNotSkippedAsync();

        await AdminPages.GoToServiceLevelAgreementAsync(AdminSolutionName);
        await AssertHeadingLevelsNotSkippedAsync();

        await AdminPages.GoToServiceAvailabilityTimesAsync(AdminSolutionName);
        await AssertHeadingLevelsNotSkippedAsync();

        await AdminPages.GoToSupportContactDetailsAsync(AdminSolutionName);
        await AssertHeadingLevelsNotSkippedAsync();

        await AdminPages.GoToServiceLevelsAsync(AdminSolutionName);
        await AssertHeadingLevelsNotSkippedAsync();
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task ManageSolution_FieldsetsHaveLegends()
    {
        await AdminPages.LoginAsAdminAsync();

        await AdminPages.GoToManageSolutionsFilterAsync();
        await AssertFirstFieldsetHasLegendAsync();

        await AdminPages.GoToAddHostingTypeAsync(AdminSolutionName);
        await AssertFirstFieldsetHasLegendAsync();

        await AdminPages.GoToPublicCloudHostingAsync(AdminSolutionName);
        await AssertFirstFieldsetHasLegendAsync();

        await AdminPages.GoToListPriceTypeAsync(AdminSolutionName);
        await AssertFirstFieldsetHasLegendAsync();
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task SupplierIntegrations_AccessibilityScan()
    {
        await AdminPages.LoginAsAdminAsync();
        await AdminPages.GoToSolutionInteroperabilityAsync(AdminSolutionName);
        await AssertNoBlockingAccessibilityViolationsAsync("Supplier integrations (Interoperability edit)");
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task AssociatedServices_FieldsetAndLabelsValid()
    {
        await AdminPages.LoginAsAdminAsync();
        await AdminPages.GoToSolutionAssociatedServicesAsync(AdminSolutionName);

        await AssertFirstFieldsetHasLegendAsync();
        await AssertNoEmptyFormLabelsAsync();
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task InteroperabilitySolutionPage_HeadingsAreH2()
    {
        await OrderPages.GoToSolutionSummaryPageAsync("AccuRx");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Interoperability" }).ClickAsync();

        await AssertHeadingLevelAsync("NHS assured integrations", 2);
        await AssertHeadingLevelAsync("Supplier asserted integrations", 2);
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task SupplierIntegrations_NoRedundantLinks()
    {
        await AdminPages.LoginAsAdminAsync();

        await AdminPages.GoToAddIntegrationTypeAsync("IM1");
        await AssertNoRedundantLinksAsync();

        await AdminPages.GoToAdminDashboardAsync();
        await AdminPages.GoToEditIntegrationTypeAsync("IM1", "Bulk");
        await AssertNoRedundantLinksAsync();
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task ManageContractingVehicles_NoRedundantLinks()
    {
        await AdminPages.LoginAsAdminAsync();

        await AdminPages.GoToEditContractingVehicleAsync("Advanced Telephony");
        await AssertNoRedundantLinksAsync();

        await AdminPages.GoToExpireContractingVehicleAsync();
        await AssertNoRedundantLinksAsync();
        await AssertHeadingLevelsNotSkippedAsync();

        await AdminPages.GoToAdminDashboardAsync();
        await AdminPages.GoToEditIntegrationTypeAsync("IM1", "Bulk");
        await AssertNoRedundantLinksAsync();
    }

    [Fact]
    [Trait("Category", Categories.Accessibility)]
    public async Task SupplierDefinedEpics_AccessibilityChecks()
    {
        await AdminPages.LoginAsAdminAsync();

        await AdminPages.GoToSupplierDefinedEpicsAsync();
        await AssertHeadingLevelsNotSkippedAsync();

        await AdminPages.GoToEditSupplierDefinedEpicAsync("Alert practice if expected response times are exceeded");
        await AssertHeadingLevelsNotSkippedAsync();
        await AssertNoLayoutTablesAsync();
        await AssertNoRedundantLinksAsync();
    }
}
