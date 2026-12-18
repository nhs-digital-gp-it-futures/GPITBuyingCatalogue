using Microsoft.Playwright;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Admin.ContractingVehicles;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Admin.EmailDomains;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Admin.Interoperability;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Admin.Solutions;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Admin.SupplierDefinedEpics;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Admin.Suppliers;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Admin.Users;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Login;
using NHSD.GPIT.BuyingCatalogue.PlaywrightTests.TestData;
using static Microsoft.Playwright.Assertions;
using Xunit.Abstractions;

namespace NHSD.GPIT.BuyingCatalogue.PlaywrightTests.Pages.Admin;

public class AdminPages
{
    private readonly ITestOutputHelper _output;
    private readonly AdminTestData _data;
    private readonly string _baseUrl;
    private readonly IPage _page;

    public LoginPage Login { get; }
    public AdminDashboardPage Dashboard { get; }
    public ManageUsersPage ManageUsers { get; }
    public AddUserPage AddUser { get; }
    public AllowedEmailDomainsPage AllowedEmailDomains { get; }
    public AddEmailDomainPage AddEmailDomain { get; }
    public DeleteEmailDomainPage DeleteEmailDomain { get; }
    public ManageContractingVehiclesPage ManageContractingVehicles { get; }
    public AddContractingVehiclePage AddContractingVehicle { get; }
    public SupplierDefinedEpicsPage SupplierDefinedEpics { get; }
    public AddSupplierDefinedEpicCapabilitiesPage AddSupplierDefinedEpicCaps { get; }
    public AddSupplierDefinedEpicDetailsPage AddSupplierDefinedEpicDetails { get; }
    public ManageInteroperabilityPage ManageInteroperability { get; }
    public IntegrationTypePage IntegrationType { get; }
    public AddIntegrationTypePage AddIntegrationType { get; }
    public ManageSuppliersPage ManageSuppliers { get; }
    public AddSupplierDetailsPage AddSupplierDetails { get; }
    public SupplierInformationPage SupplierInformation { get; }
    public SupplierAddressPage SupplierAddress { get; }
    public SupplierContactsPage SupplierContacts { get; }
    public AddSupplierContactPage AddSupplierContact { get; }
    public SupplierStatusPage SupplierStatus { get; }
    public ManageSolutionsPage ManageSolutions { get; }
    public AddSolutionPage AddSolution { get; }

    public AdminPages(IPage page, ITestOutputHelper output, string baseUrl, AdminTestData data)
    {
        _output = output;
        _data = data;
        _baseUrl = baseUrl;
        _page = page;

        Login = new LoginPage(page);
        Dashboard = new AdminDashboardPage(page);
        ManageUsers = new ManageUsersPage(page);
        AddUser = new AddUserPage(page);
        AllowedEmailDomains = new AllowedEmailDomainsPage(page);
        AddEmailDomain = new AddEmailDomainPage(page);
        DeleteEmailDomain = new DeleteEmailDomainPage(page);
        ManageContractingVehicles = new ManageContractingVehiclesPage(page);
        AddContractingVehicle = new AddContractingVehiclePage(page);
        SupplierDefinedEpics = new SupplierDefinedEpicsPage(page);
        AddSupplierDefinedEpicCaps = new AddSupplierDefinedEpicCapabilitiesPage(page);
        AddSupplierDefinedEpicDetails = new AddSupplierDefinedEpicDetailsPage(page);
        ManageInteroperability = new ManageInteroperabilityPage(page);
        IntegrationType = new IntegrationTypePage(page);
        AddIntegrationType = new AddIntegrationTypePage(page);
        ManageSuppliers = new ManageSuppliersPage(page);
        AddSupplierDetails = new AddSupplierDetailsPage(page);
        SupplierInformation = new SupplierInformationPage(page);
        SupplierAddress = new SupplierAddressPage(page);
        SupplierContacts = new SupplierContactsPage(page);
        AddSupplierContact = new AddSupplierContactPage(page);
        SupplierStatus = new SupplierStatusPage(page);
        ManageSolutions = new ManageSolutionsPage(page);
        AddSolution = new AddSolutionPage(page);
    }

    public async Task LoginAsAdminAsync()
    {
        _output.WriteLine("Admin login");
        await Login.NavigateAsync(_baseUrl);
        await Login.LoginAsync(_data.Email, _data.Password);
        await Login.AssertLoginSuccessfulAsync("Buying Catalogue admin");
    }

    public async Task LoginAsOnboardingUserAsync()
    {
        _output.WriteLine("Onboarding login");
        await Login.NavigateAsync(_baseUrl);
        await Login.LoginAsync(_data.OnboardingEmail, _data.Password);
        await Login.AssertLoginSuccessfulAsync("Buying Catalogue admin");
    }

    public async Task CreateNewUserAsync(
        string organisation, string firstName, string lastName,
        string email, string accountType, string accountStatus)
    {
        _output.WriteLine($"Create new user: {firstName} {lastName}");
        await Dashboard.GoToManageUsersAsync();
        await ManageUsers.AssertOnPageAsync();
        await ManageUsers.GoToAddNewUserAsync();
        await AddUser.AssertOnPageAsync();
        await AddUser.AddUserAsync(organisation, firstName, lastName, email, accountType, accountStatus);
        await ManageUsers.AssertOnPageAsync();
        await ManageUsers.AssertUserExistsAsync(email);
    }

    public async Task CreateEmailDomainAsync(string domain)
    {
        _output.WriteLine($"Create email domain: {domain}");
        await Dashboard.GoToManageEmailDomainsAsync();
        await AllowedEmailDomains.AssertOnPageAsync();
        await AllowedEmailDomains.GoToAddEmailDomainAsync();
        await AddEmailDomain.AssertOnPageAsync();
        await AddEmailDomain.AddEmailDomainAsync(domain);
        await AllowedEmailDomains.AssertOnPageAsync();
    }

    public async Task DeleteEmailDomainAsync(string domain)
    {
        _output.WriteLine($"Delete email domain: {domain}");
        await AllowedEmailDomains.DeleteEmailDomainAsync(domain);
        await DeleteEmailDomain.AssertOnPageAsync();
        await DeleteEmailDomain.ConfirmDeleteAsync();
        await AllowedEmailDomains.AssertOnPageAsync();
    }

    public async Task CreateContractingVehicleAsync(string name, string maxDuration, string[] fundingTypes)
    {
        _output.WriteLine($"Create contracting vehicle: {name}");
        await Dashboard.GoToManageContractingVehiclesAsync();
        await ManageContractingVehicles.AssertOnPageAsync();
        await ManageContractingVehicles.GoToAddNewAsync();
        await AddContractingVehicle.AssertOnPageAsync();
        await AddContractingVehicle.AddAsync(name, maxDuration, fundingTypes);
        await ManageContractingVehicles.AssertOnPageAsync();
        await ManageContractingVehicles.AssertContractingVehicleExistsAsync(name);
    }

    public async Task CreateSupplierDefinedEpicAsync(string name, string description, string capability)
    {
        _output.WriteLine($"Create supplier defined Epic: {name}");
        await Dashboard.GoToManageSupplierDefinedEpicsAsync();
        await SupplierDefinedEpics.AssertOnPageAsync();
        await SupplierDefinedEpics.GoToAddNewAsync();
        await AddSupplierDefinedEpicCaps.AssertOnPageAsync();
        await AddSupplierDefinedEpicCaps.SelectCapabilityAndContinueAsync(capability);
        await AddSupplierDefinedEpicDetails.AssertOnPageAsync();
        await AddSupplierDefinedEpicDetails.AddAsync(name, description);
        await SupplierDefinedEpics.AssertOnPageAsync();
        await SupplierDefinedEpics.AssertEpicExistsAsync(name);
    }

    public async Task GoToManageInteroperabilityAsync()
    {
        _output.WriteLine("Go to manage interoperability");
        await Dashboard.GoToManageInteroperabilityAsync();
        await ManageInteroperability.AssertOnPageAsync();
    }

    public async Task AddIntegrationTypeAsync(string integrationType, string name, string description = "")
    {
        _output.WriteLine($"Add integration type to {integrationType}: {name}");
        await ManageInteroperability.OpenIntegrationTypeAsync(integrationType);
        await IntegrationType.AssertOnPageAsync(integrationType);
        await IntegrationType.GoToAddNewAsync();
        await AddIntegrationType.AssertOnPageAsync();
        await AddIntegrationType.AddAsync(name, description);
        await IntegrationType.AssertOnPageAsync(integrationType);
        await IntegrationType.AssertIntegrationTypeExistsAsync(name);
        await IntegrationType.GoBackAsync();
    }

    public async Task CreateSupplierAsync(
        string name, string legalName, string about,
        SupplierAddress address, SupplierContact contact)
    {
        _output.WriteLine($"Create supplier: {name}");
        await Dashboard.GoToManageSuppliersAsync();
        await ManageSuppliers.GoToAddSupplierAsync();
        await AddSupplierDetails.AssertOnPageAsync();
        await AddSupplierDetails.AddAsync(name, legalName, about);

        await SupplierInformation.GoToEditAddressAsync();
        await SupplierAddress.AssertOnPageAsync();
        await SupplierAddress.AddAsync(address);
        await SupplierInformation.AssertOnPageAsync();

        await SupplierInformation.GoToEditContactsAsync();
        await SupplierContacts.AssertOnPageAsync();
        await SupplierContacts.GoToAddContactAsync();
        await AddSupplierContact.AddAsync(contact);
        await SupplierContacts.AssertOnPageAsync();
        await SupplierContacts.ContinueAsync();

        await SupplierStatus.SetStatusAndSaveAsync("Active");
        await ManageSuppliers.AssertOnPageAsync();
        await ManageSuppliers.AssertSupplierExistsAsync(name);
    }

    public async Task CreateSolutionAsync(AdminTestData data, string supplierValue, string framework, string supplierContactName)
    {
        _output.WriteLine($"Create catalogue solution: {data.SolutionName}");
        await Dashboard.GoToManageCatalogueSolutionsAsync();
        await ManageSolutions.AssertOnPageAsync();
        await ManageSolutions.GoToAddSolutionAsync();
        await AddSolution.AssertOnPageAsync();

        await AddSolution.CreateSolutionAsync(data.SolutionName, supplierValue, framework);
        await AddSolution.AddDescriptionAsync(data.SolutionSummary, data.SolutionFullDescription);
        await AddSolution.AddFeaturesAsync(data.SolutionFeature1, data.SolutionFeature2);
        await AddSolution.AddApplicationTypeAsync(data.StorageSpace, data.ProcessingPower);
        await AddSolution.AddHostingTypeAsync(data.HostingSummary, data.HostingDataCentreModel);
        await AddSolution.AddListPriceAsync();
        await AddSolution.AddCapabilitiesAsync();
        await AddSolution.AddSupplierDetailsAsync(supplierContactName);
        await AddSolution.AddServiceLevelAgreementAsync(
            data.SlaSupportType, data.SlaServiceType, data.SlaServiceLevel, data.SlaHowMeasured);
        await AddSolution.PublishSolutionAsync();
        await ManageSolutions.AssertSolutionExistsAsync(data.SolutionName);
    }

    public async Task GoToAddFlatListPriceAsync(string solutionName)
    {
        await GoToListPriceTypeAsync(solutionName);
        await _page.GetByRole(AriaRole.Radio, new() { Name = "Flat price" }).CheckAsync();
        await _page.GetByRole(AriaRole.Button, new() { Name = "Save and continue" }).ClickAsync();
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Add a flat list price" }).WaitForAsync();
    }

    public async Task GoToAddTieredListPriceAsync(string solutionName)
    {
        await GoToListPriceTypeAsync(solutionName);
        await _page.GetByRole(AriaRole.Radio, new() { Name = "Tiered price" }).CheckAsync();
        await _page.GetByRole(AriaRole.Button, new() { Name = "Save and continue" }).ClickAsync();
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Add a tiered list price" }).WaitForAsync();
    }

    public async Task GoToEditFlatListPriceAsync(string solutionName)
    {
        await ReturnToSolutionEditAsync(solutionName);
        await OpenSectionAsync("List price");
        await _page.GetByRole(AriaRole.Heading, new() { Name = "List price" }).WaitForAsync();
        await _page.GetByRole(AriaRole.Link, new() { Name = "Edit price" }).ClickAsync();
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Edit a flat list price" }).WaitForAsync();
    }

    public async Task GoToStandardDetailsAsync(string solutionName)
    {
        await ReturnToSolutionEditAsync(solutionName);
        await OpenSectionAsync("Standards");
        await _page.GetByRole(AriaRole.Row, new() { Name = "Business Continuity & Disaster Recovery" })
            .GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Business Continuity & Disaster Recovery status" }).WaitForAsync();
    }

    public async Task GoToServiceLevelAgreementAsync(string solutionName)
    {
        await ReturnToSolutionEditAsync(solutionName);
        await OpenSectionAsync("Service Level Agreement");
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Service Level Agreement" }).WaitForAsync();
    }

    public async Task GoToServiceAvailabilityTimesAsync(string solutionName)
    {
        await GoToServiceLevelAgreementAsync(solutionName);
        await _page.GetByRole(AriaRole.Link, new() { Name = "Add availability times" }).ClickAsync();
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Service availability times" }).WaitForAsync();
    }

    public async Task GoToSupportContactDetailsAsync(string solutionName)
    {
        await GoToServiceLevelAgreementAsync(solutionName);
        await _page.GetByRole(AriaRole.Link, new() { Name = "Add contact details" }).ClickAsync();
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Support contact details" }).WaitForAsync();
    }

    public async Task GoToServiceLevelsAsync(string solutionName)
    {
        await GoToServiceLevelAgreementAsync(solutionName);
        await _page.GetByRole(AriaRole.Link, new() { Name = "Add service levels" }).ClickAsync();
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Service levels" }).WaitForAsync();
    }

    public async Task GoToManageSolutionsFilterAsync()
    {
        await Dashboard.GoToManageCatalogueSolutionsAsync();
        await ManageSolutions.AssertOnPageAsync();
        await _page.Locator("summary").Filter(new() { HasText = "Filter catalogue solutions" }).ClickAsync();
    }
    
    public async Task GoToAddHostingTypeAsync(string solutionName)
    {
        await ReturnToSolutionEditAsync(solutionName);
        await OpenSectionAsync("Hosting type");
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Hosting type" }).WaitForAsync();
        await _page.GetByRole(AriaRole.Link, new() { Name = "Add a hosting type" }).ClickAsync();
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Add a hosting type" }).WaitForAsync();
    }

    public async Task GoToPublicCloudHostingAsync(string solutionName)
    {
        await ReturnToSolutionEditAsync(solutionName);
        await OpenSectionAsync("Hosting type");
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Hosting type" }).WaitForAsync();
        await _page.GetByRole(AriaRole.Row, new() { Name = "Public cloud" })
            .GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Public cloud hosting" }).WaitForAsync();
    }

    public async Task GoToListPriceTypeAsync(string solutionName)
    {
        await ReturnToSolutionEditAsync(solutionName);
        await OpenSectionAsync("List price");
        await _page.GetByRole(AriaRole.Heading, new() { Name = "List price" }).WaitForAsync();
        await _page.GetByRole(AriaRole.Link, new() { Name = "Add a list price" }).ClickAsync();
        await _page.GetByRole(AriaRole.Heading, new() { Name = "List price type" }).WaitForAsync();
    }

    public async Task GoToSolutionInteroperabilityAsync(string solutionName)
    {
        await GoToSolutionEditAsync(solutionName);
        await OpenSectionAsync("Interoperability");
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Interoperability" }).WaitForAsync();
    }

    public async Task GoToSolutionAssociatedServicesAsync(string solutionName)
    {
        await GoToSolutionEditAsync(solutionName);
        await OpenSectionAsync("Associated Services");
        await _page.GetByRole(AriaRole.Heading, new() { Name = "Associated services" }).WaitForAsync();
    }

    public async Task GoToAddIntegrationTypeAsync(string integrationType)
    {
        _output.WriteLine($"Go to add integration type: {integrationType}");
        await GoToManageInteroperabilityAsync();
        await ManageInteroperability.OpenIntegrationTypeAsync(integrationType);
        await IntegrationType.AssertOnPageAsync(integrationType);
        await IntegrationType.GoToAddNewAsync();
        await AddIntegrationType.AssertOnPageAsync();
    }

    public async Task GoToEditIntegrationTypeAsync(string integrationType, string name)
    {
        _output.WriteLine($"Go to edit integration type: {integrationType} / {name}");
        await GoToManageInteroperabilityAsync();
        await ManageInteroperability.OpenIntegrationTypeAsync(integrationType);
        await IntegrationType.AssertOnPageAsync(integrationType);
        await IntegrationType.GoToEditAsync(name);
        await Expect(_page.GetByRole(AriaRole.Heading, new() { Name = "Edit integration type" })).ToBeVisibleAsync();
    }

    public async Task GoToEditContractingVehicleAsync(string name)
    {
        _output.WriteLine($"Go to edit contracting vehicle: {name}");
        await Dashboard.GoToManageContractingVehiclesAsync();
        await ManageContractingVehicles.AssertOnPageAsync();
        await ManageContractingVehicles.GoToEditAsync(name);
        await Expect(_page.GetByRole(AriaRole.Heading, new() { Name = "Edit Contracting vehicle" })).ToBeVisibleAsync();
    }

    public async Task GoToExpireContractingVehicleAsync()
    {
        _output.WriteLine("Go to expire contracting vehicle");
        await _page.GetByRole(AriaRole.Link, new() { Name = "Expire this contracting vehicle" }).ClickAsync();
        await Expect(_page.GetByRole(AriaRole.Heading, new() { Name = "Are you sure you want to mark this framework as expired?" })).ToBeVisibleAsync();
    }

    public async Task GoToAdminDashboardAsync()
    {
        _output.WriteLine("Go to admin dashboard");
        await _page.GetByRole(AriaRole.Link, new() { Name = "Home", Exact = true }).ClickAsync();
        await Expect(_page.GetByRole(AriaRole.Heading, new() { Name = "Buying Catalogue admin" })).ToBeVisibleAsync();
    }

    public async Task GoToSupplierDefinedEpicsAsync()
    {
        _output.WriteLine("Go to supplier defined Epics");
        await Dashboard.GoToManageSupplierDefinedEpicsAsync();
        await SupplierDefinedEpics.AssertOnPageAsync();
    }

    public async Task GoToEditSupplierDefinedEpicAsync(string name)
    {
        _output.WriteLine($"Go to edit supplier defined Epic: {name}");
        await SupplierDefinedEpics.GoToEditAsync(name);
        await Expect(_page.GetByRole(AriaRole.Heading, new() { Name = "Supplier defined Epic information" })).ToBeVisibleAsync();
    }

    // --- Accessibility navigation: shared helpers
    private async Task GoToSolutionEditAsync(string solutionName)
    {
        await Dashboard.GoToManageCatalogueSolutionsAsync();
        await ManageSolutions.AssertOnPageAsync();
        await _page.GetByRole(AriaRole.Row, new() { Name = solutionName })
            .GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        await _page.GetByRole(AriaRole.Heading, new() { Name = solutionName }).WaitForAsync();
    }

    private async Task OpenSectionAsync(string section)
    {
        await _page.GetByRole(AriaRole.Row, new() { Name = section })
            .GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
    }

    private async Task ReturnToSolutionEditAsync(string solutionName)
    {
        await _page.GetByRole(AriaRole.Link, new() { Name = "Catalogue solutions", Exact = true }).ClickAsync();
        await _page.GetByRole(AriaRole.Row, new() { Name = solutionName })
            .GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();
        await _page.GetByRole(AriaRole.Heading, new() { Name = solutionName }).WaitForAsync();
    }
}
