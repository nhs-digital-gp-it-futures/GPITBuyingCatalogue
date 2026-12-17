using System.Diagnostics.CodeAnalysis;

namespace NHSD.GPIT.BuyingCatalogue.ServiceContracts.Storage;

[ExcludeFromCodeCoverage]
public class AzureSettings
{
    public string ConnectionString { get; set; }

    public string ClientId { get; set; }

    public string AccountName { get; set; }

    public string VaultName { get; set; }

    public string KeyName { get; set; }
}
