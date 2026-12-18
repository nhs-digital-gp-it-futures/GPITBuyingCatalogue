using System;
using System.Diagnostics.CodeAnalysis;
using System.IO.Compression;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Identity;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Net.Http.Headers;
using NHSD.GPIT.BuyingCatalogue.EntityFramework;
using NHSD.GPIT.BuyingCatalogue.EntityFramework.Users.Models;
using NHSD.GPIT.BuyingCatalogue.Framework.Constants;
using NHSD.GPIT.BuyingCatalogue.Framework.Environments;
using NHSD.GPIT.BuyingCatalogue.Framework.Identity;
using NHSD.GPIT.BuyingCatalogue.Framework.Settings;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Email;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Identity;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Jwks;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Organisations;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Security;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Security.Models;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Storage;
using NHSD.GPIT.BuyingCatalogue.Services.Email;
using NHSD.GPIT.BuyingCatalogue.Services.Identity;
using NHSD.GPIT.BuyingCatalogue.Services.Jwks;
using NHSD.GPIT.BuyingCatalogue.Services.Organisations;
using NHSD.GPIT.BuyingCatalogue.Services.Security;
using NHSD.GPIT.BuyingCatalogue.WebApp.Areas.Admin.Validators;
using NHSD.GPIT.BuyingCatalogue.WebApp.Extensions;
using NHSD.GPIT.BuyingCatalogue.WebApp.Models;
using NHSD.GPIT.BuyingCatalogue.WebApp.Validation;
using Notify.Client;
using Notify.Interfaces;
using SameSiteMode = Microsoft.AspNetCore.Http.SameSiteMode;

namespace NHSD.GPIT.BuyingCatalogue.WebApp
{
    [ExcludeFromCodeCoverage]
    public static class ServiceCollectionExtensions
    {
        private const int DefaultSessionTimeout = 60;
        private const string BuyingCatalogueDbConnectionEnvironmentVariable = "BC_DB_CONNECTION";
        private const string BuyingCatalogueDomainNameEnvironmentVariable = "DOMAIN_NAME";
        private const string BuyingCataloguePdfEnvironmentVariable = "USE_SSL_FOR_PDF";
        private const string SessionIdleTimeoutEnvironmentVariable = "SESSION_IDLE_TIMEOUT";

        extension(IServiceCollection services)
        {
            public void ConfigureAuthorization()
            {
                services.AddAuthorizationBuilder()
                    .AddPolicy("AdminOnly", policy => policy.RequireClaim(
                            ClaimTypes.Role,
                            OrganisationFunction.Authority.Name))
                    .AddPolicy("Buyer", policy => policy.RequireClaim(
                            ClaimTypes.Role,
                            OrganisationFunction.Buyer.Name))
                    .AddPolicy("ManageCatalogueSolutions", policy => policy.RequireClaim(
                        CataloguePermissions.ClaimType,
                        CataloguePermissions.ManageCatalogueSolutions))
                    .AddPolicy("ManageContractingVehicles", policy => policy.RequireClaim(
                        CataloguePermissions.ClaimType,
                        CataloguePermissions.ManageContractingVehicles))
                    .AddPolicy("ManageSupplierDefinedEpics", policy => policy.RequireClaim(
                        CataloguePermissions.ClaimType,
                        CataloguePermissions.ManageSupplierDefinedEpics))
                    .AddPolicy("ManageCapabilitiesAndEpics", policy => policy.RequireClaim(
                        CataloguePermissions.ClaimType,
                        CataloguePermissions.ManageCapabilitiesAndEpics))
                    .AddPolicy("ManageInteroperability", policy => policy.RequireClaim(
                        CataloguePermissions.ClaimType,
                        CataloguePermissions.ManageInteroperability))
                    .AddPolicy("ManageBuyerOrganisations", policy => policy.RequireClaim(
                        CataloguePermissions.ClaimType,
                        CataloguePermissions.ManageBuyerOrganisations))
                    .AddPolicy("ManageSupplierOrganisations", policy => policy.RequireClaim(
                        CataloguePermissions.ClaimType,
                        CataloguePermissions.ManageSupplierOrganisations))
                    .AddPolicy("ManageCapabilities", policy => policy.RequireClaim(
                        CataloguePermissions.ClaimType,
                        CataloguePermissions.ManageCapabilities))
                    .AddPolicy("ManageEpics", policy => policy.RequireClaim(
                        CataloguePermissions.ClaimType,
                        CataloguePermissions.ManageEpics))
                    .AddPolicy("ManageUsers", policy => policy.RequireClaim(
                        CataloguePermissions.ClaimType,
                        CataloguePermissions.ManageUsers))
                    .AddPolicy("ManageAllowedEmailDomains", policy => policy.RequireClaim(
                        CataloguePermissions.ClaimType,
                        CataloguePermissions.ManageAllowedEmailDomains))
                    .AddPolicy("ManageAccountCreationRequests", policy => policy.RequireClaim(
                        CataloguePermissions.ClaimType,
                        CataloguePermissions.ManageAccountCreationRequests))
                    .AddPolicy("ManageAllOrders", policy => policy.RequireClaim(
                        CataloguePermissions.ClaimType,
                        CataloguePermissions.ManageAllOrders))
                    .AddPolicy("Development", policy => policy.Requirements.Add(new DevelopmentRequirement()));
            }

            public void ConfigureCookies(IConfiguration configuration)
            {
                var cookieExpiration = configuration.GetSection("cookieExpiration").Get<CookieExpirationSettings>();

                var sessionIdleTimeout = configuration.GetValue<int?>(SessionIdleTimeoutEnvironmentVariable) ?? DefaultSessionTimeout;

                services.ConfigureApplicationCookie(options =>
                {
                    options.Cookie.Name = "user-session";
                    options.LoginPath = "/Identity/Account/Login";
                    options.LogoutPath = "/Identity/Account/Logout";
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.SameSite = SameSiteMode.Strict;
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(sessionIdleTimeout);
                    options.SlidingExpiration = cookieExpiration.SlidingExpiration;
                    options.AccessDeniedPath = "/unauthorized";

                    options.Events = new CookieAuthenticationEvents
                    {
                        OnRedirectToLogin = ctx =>
                        {
                            var relativeRedirectUri = new Uri(ctx.RedirectUri).PathAndQuery;
                            ctx.Response.Headers[HeaderNames.Location] = relativeRedirectUri;
                            ctx.Response.StatusCode = StatusCodes.Status302Found;
                            return Task.CompletedTask;
                        },
                        OnValidatePrincipal = SecurityStampValidator.ValidatePrincipalAsync,
                    };
                });

                services.AddAntiforgery(options =>
                {
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.Name = "antiforgery";
                });

                services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(0));
            }

            public void ConfigureOds(IConfiguration configuration)
            {
                var odsSettings = configuration.GetSection("Ods").Get<OdsSettings>();

                services.AddSingleton(odsSettings);

                services.AddScoped<IOdsService, TrudOdsService>();
            }

            public void ConfigureDbContexts(IConfiguration configuration)
            {
                var buyingCatalogueConnectionString = configuration.GetValue<string>(BuyingCatalogueDbConnectionEnvironmentVariable);

                if (string.IsNullOrWhiteSpace(buyingCatalogueConnectionString))
                    throw new InvalidOperationException($"Environment variable '{BuyingCatalogueDbConnectionEnvironmentVariable}' must be set for the database connection string");

                services.AddDbContext<BuyingCatalogueDbContext>(options => options.UseSqlServer(buyingCatalogueConnectionString));
            }

            public void ConfigureSession(IConfiguration configuration)
            {
                var buyingCatalogueConnectionString = configuration.GetValue<string>(BuyingCatalogueDbConnectionEnvironmentVariable);

                if (string.IsNullOrWhiteSpace(buyingCatalogueConnectionString))
                    throw new InvalidOperationException($"Environment variable '{BuyingCatalogueDbConnectionEnvironmentVariable}' must be set for the database connection string");

                var sessionIdleTimeout = configuration.GetValue<int?>(SessionIdleTimeoutEnvironmentVariable) ?? DefaultSessionTimeout;

                services.AddDistributedSqlServerCache(options =>
                {
                    options.ConnectionString = buyingCatalogueConnectionString;
                    options.SchemaName = "cache";
                    options.TableName = "SessionData";
                });

                services.AddSession(options =>
                {
                    options.IdleTimeout = TimeSpan.FromMinutes(sessionIdleTimeout);
                    options.Cookie.IsEssential = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                });
            }

            public void ConfigureDisabledErrorMessage(IConfiguration configuration)
            {
                var disabledErrorMessage = configuration.GetSection("disabledErrorMessage").Get<DisabledErrorMessageSettings>();
                services.AddSingleton(disabledErrorMessage);
            }

            public void ConfigureDomainName(IConfiguration configuration)
            {
                var domain = configuration.GetValue<string>(BuyingCatalogueDomainNameEnvironmentVariable);

                if (string.IsNullOrWhiteSpace(domain))
                    throw new InvalidOperationException($"Environment variable '{BuyingCatalogueDomainNameEnvironmentVariable}' must be set for the domain name");

                var domainNameSettings = new DomainNameSettings { DomainName = domain };
                services.AddSingleton(domainNameSettings);
            }

            public void ConfigurePdf(IConfiguration configuration)
            {
                var useSsl = configuration.GetValue<bool?>(BuyingCataloguePdfEnvironmentVariable) ?? false;

                var pdfSettings = new PdfSettings { UseSslForPdf = useSsl };
                services.AddSingleton(pdfSettings);
            }

            public IServiceCollection ConfigurePriceTiersCap(IConfiguration configuration)
            {
                var priceTiersCapSettings = configuration.GetSection("priceTiersCap").Get<PriceTiersCapSettings>();
                services.AddSingleton(priceTiersCapSettings);

                return services;
            }

            public IServiceCollection ConfigureTermsOfUseSettings(IConfiguration configuration)
            {
                var termsOfUseSettings = configuration.GetSection("termsOfUse").Get<TermsOfUseSettings>();

                services.AddSingleton(termsOfUseSettings);

                return services;
            }

            public IServiceCollection ConfigureConsentCookieSettings(IConfiguration configuration)
            {
                var cookieExpiration = configuration.GetSection("cookieExpiration").Get<CookieExpirationSettings>();
                cookieExpiration.ConsentExpiration = configuration.GetValue<TimeSpan>(CatalogueCookies.BuyingCatalogueConsentExpiration);

                services.AddSingleton(cookieExpiration);

                return services;
            }

            public IServiceCollection ConfigureCallOffTermsSettings(IConfiguration configuration)
            {
                var callOffTermsSettings = configuration.GetSection("callOffTerms").Get<CallOffTermsSettings>();

                services.AddSingleton(callOffTermsSettings);

                return services;
            }

            public IServiceCollection ConfigureCacheKeySettings(IConfiguration configuration)
            {
                var filterCacheKeySettings = configuration.GetSection(FilterCacheKeysSettings.SectionName).Get<FilterCacheKeysSettings>();
                services.AddSingleton(filterCacheKeySettings);

                var gpPracticeCacheKeySettings = configuration.GetSection(GpPracticeCacheKeysSettings.SectionName).Get<GpPracticeCacheKeysSettings>();
                services.AddSingleton(gpPracticeCacheKeySettings);

                return services;
            }

            public void ConfigureIdentity(IConfiguration configuration)
            {
                var passwordSettings = configuration.GetSection("password").Get<PasswordSettings>();

                services.AddTransient<IUserClaimsPrincipalFactory<AspNetUser>, CatalogueUserClaimsPrincipalFactory>();

                services.AddIdentity<AspNetUser, AspNetRole>(o =>
                    {
                        PasswordValidator.ConfigurePasswordOptions(o.Password);

                        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(passwordSettings.LockOutTimeInMinutes);
                        o.Lockout.MaxFailedAccessAttempts = passwordSettings.MaxAccessFailedAttempts;
                    })
                    .AddEntityFrameworkStores<BuyingCatalogueDbContext>()
                    .AddTokenProvider<DataProtectorTokenProvider<AspNetUser>>(TokenOptions.DefaultProvider)
                    .AddPasswordValidator<PasswordValidator>();
            }

            public void ConfigurePassword(IConfiguration configuration)
            {
                var passwordSettings = configuration.GetSection("password").Get<PasswordSettings>();
                services.AddSingleton(passwordSettings);
                services.AddScoped<IPasswordService, PasswordService>();
                services.AddScoped<IPasswordResetCallback, PasswordResetCallback>();
            }

            public IServiceCollection ConfigureGovNotify(IConfiguration configuration)
            {
                var notifyApiKey = configuration.GetValue<string>("NOTIFY_API_KEY");
                if (!string.IsNullOrWhiteSpace(notifyApiKey))
                {
                    services.AddScoped<IAsyncNotificationClient, NotificationClient>(_ => new NotificationClient(notifyApiKey));
                    services.AddScoped<IGovNotifyEmailService, GovNotifyEmailService>();
                }
                else
                {
                    services.AddScoped<IGovNotifyEmailService, FakeGovNotifyEmailService>();
                }

                return services;
            }

            public IServiceCollection ConfigureAnalyticsSettings(IConfiguration configuration)
            {
                var analyticsSettings = configuration.GetSection(AnalyticsSettings.Key).Get<AnalyticsSettings>();
                services.AddSingleton(analyticsSettings);

                return services;
            }

            public IServiceCollection ConfigureImportPracticeListMessageSettings(IConfiguration configuration)
            {
                var settings = configuration.GetSection("importPracticeListMessage").Get<ImportPracticeListMessageSettings>();
                services.AddSingleton(settings);

                return services;
            }

            public IServiceCollection ConfigureNominateOrganisationMessageSettings(IConfiguration configuration)
            {
                var settings = configuration.GetSection("nominateOrganisationMessage").Get<NominateOrganisationMessageSettings>();
                services.AddSingleton(settings);

                return services;
            }

            public IServiceCollection ConfigureOrderMessageSettings(IConfiguration configuration)
            {
                var orderMessageSettings = configuration.GetSection("orderMessage").Get<OrderMessageSettings>();
                services.AddSingleton(orderMessageSettings);

                return services;
            }

            public IServiceCollection ConfigureProcurementHubMessageSettings(IConfiguration configuration)
            {
                var settings = configuration.GetSection("procurementHubMessage").Get<ProcurementHubMessageSettings>();
                services.AddSingleton(settings);

                return services;
            }

            public IServiceCollection ConfigureRequestAccountMessageSettings(IConfiguration configuration)
            {
                var settings = configuration.GetSection("requestAccountMessage").Get<RequestAccountMessageSettings>();
                services.AddSingleton(settings);

                return services;
            }

            public void ConfigureRegistration(IConfiguration configuration)
            {
                var registrationSettings = configuration.GetSection("accountTemplates").Get<AccountTemplateSettings>();
                services.AddSingleton(registrationSettings);
            }

            public void ConfigureContactUs(IConfiguration configuration)
            {
                var contactUsSettings = configuration.GetSection("contactUs").Get<ContactUsSettings>();
                services.AddSingleton(contactUsSettings);
            }

            public void ConfigureDataProtection(IConfiguration configuration)
            {
                var dataProtectionAppName = configuration.GetValue<string>("dataProtection:applicationName");

                services.AddDataProtection()
                    .SetApplicationName(dataProtectionAppName)
                    .PersistKeysToDbContext<BuyingCatalogueDbContext>();
            }

            public void ConfigureResponseCompression()
            {
                services.AddResponseCompression(opt =>
                {
                    opt.Providers.Add<GzipCompressionProvider>();
                    opt.Providers.Add<BrotliCompressionProvider>();
                    opt.EnableForHttps = true;
                });

                services.Configure<GzipCompressionProviderOptions>(options => options.Level = CompressionLevel.Fastest);
            }

            public IServiceCollection AddFluentValidation()
            {
                return services.AddFluentValidation(
                    options =>
                    {
                        options.RegisterValidatorsFromAssemblyContaining<SolutionModelValidator>(IsCandidateValidator);
                        options.ValidatorOptions.DefaultClassLevelCascadeMode = CascadeMode.Continue;
                        options.ValidatorOptions.DefaultRuleLevelCascadeMode = CascadeMode.Stop;
                    }).AddSingleton<IValidatorInterceptor, FluentValidatorInterceptor>();

                static bool IsCandidateValidator(AssemblyScanner.AssemblyScanResult res) =>
                    res.ValidatorType.GetCustomAttribute<ChildValidatorAttribute>() is null;
            }

            public void ConfigureFormOptions()
            {
                services.Configure<FormOptions>(options =>
                {
                    options.ValueCountLimit = 16384;
                });
            }

            public void ConfigureAzureClients(AzureSettings settings)
            {
                if (CurrentEnvironment.IsDevelopment)
                {
                    services.AddTransient<IAzureKeyService, FakeAzureKeyService>();
                }

                services.AddAzureClients(builder =>
                {
                    if (!string.IsNullOrEmpty(settings.ClientId))
                    {
                        TokenCredential credential = new ManagedIdentityCredential(
                            ManagedIdentityId.FromUserAssignedClientId(
                                settings.ClientId));

                        builder.UseCredential(credential);

                        ConfigureAzureStorageClient(builder, settings, credential);
                        if (!CurrentEnvironment.IsDevelopment)
                        {
                            ConfigureAzureKeyClient(builder, settings, credential);
                        }
                    }
                    else
                    {
                        builder.AddQueueServiceClient(settings.ConnectionString);
                        builder.AddBlobServiceClient(settings.ConnectionString);
                    }
                });
            }

            public IServiceCollection ConfigureRecaptcha(IConfiguration configuration)
            {
                const string validationErrorMessage = "reCAPTCHA configuration: Site or Secret key not specified";

                services.AddOptions<RecaptchaSettings>()
                    .Bind(configuration.GetSection(nameof(RecaptchaSettings)))
                    .Validate(x => !string.IsNullOrWhiteSpace(x.SiteKey) && !string.IsNullOrWhiteSpace(x.SecretKey), validationErrorMessage)
                    .ValidateOnStart();

                services.AddHttpClient<IRecaptchaVerificationService, GoogleRecaptchaVerificationService>(
                    x =>
                    {
                        x.BaseAddress = RecaptchaSettings.GoogleRecaptchaApiUri;
                    });

                return services;
            }

            public IServiceCollection ConfigureHsts(IConfiguration configuration)
            {
                if (CurrentEnvironment.IsDevelopment) return services;

                const int defaultDays = 365;

                var maxAgeDays = configuration.GetValue<int?>("hstsMaxAgeDays") ?? defaultDays;

                services.AddHsts(
                    x =>
                    {
                        x.Preload = true;
                        x.IncludeSubDomains = true;
                        x.MaxAge = TimeSpan.FromDays(maxAgeDays);
                    });

                return services;
            }

            private static void ConfigureAzureStorageClient(
                AzureClientFactoryBuilder builder,
                AzureSettings settings,
                TokenCredential credential)
            {
                if (!string.IsNullOrEmpty(settings.AccountName))
                {
                    builder.AddQueueServiceClient(
                            new Uri($"https://{settings.AccountName}.queue.core.windows.net"))
                        .WithCredential(credential);

                    builder.AddBlobServiceClient(
                            new Uri($"https://{settings.AccountName}.blob.core.windows.net"))
                        .WithCredential(credential);
                }
            }

            private static void ConfigureAzureKeyClient(
                AzureClientFactoryBuilder builder,
                AzureSettings settings,
                TokenCredential credential)
            {
                if (!string.IsNullOrEmpty(settings.VaultName))
                {
                    builder.AddKeyClient(
                            new Uri($"https://{settings.VaultName}.vault.azure.net"))
                        .WithCredential(credential);
                }
            }
        }
    }
}
