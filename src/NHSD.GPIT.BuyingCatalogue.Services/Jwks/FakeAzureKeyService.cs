using System.Collections.Generic;
using System.Threading.Tasks;
using Azure.Security.KeyVault.Keys;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Jwks;

namespace NHSD.GPIT.BuyingCatalogue.Services.Jwks;

public class FakeAzureKeyService : IAzureKeyService
{
    public Task<IList<KeyVaultKey>> GetKeys(string keyName)
    {
        return Task.FromResult<IList<KeyVaultKey>>([]);
    }
}
