using System.Collections.Generic;
using System.Threading.Tasks;
using Azure.Security.KeyVault.Keys;

namespace NHSD.GPIT.BuyingCatalogue.ServiceContracts.Jwks;

public interface IAzureKeyService
{
    Task<IList<KeyVaultKey>> GetKeys(string keyName);
}
