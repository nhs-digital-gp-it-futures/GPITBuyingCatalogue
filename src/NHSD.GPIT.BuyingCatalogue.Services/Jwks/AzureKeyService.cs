using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Azure.Security.KeyVault.Keys;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Jwks;

namespace NHSD.GPIT.BuyingCatalogue.Services.Jwks;

public class AzureKeyService(KeyClient client) : IAzureKeyService
{
    private readonly KeyClient client = client ?? throw new ArgumentException(nameof(client));

    public async Task<IList<KeyVaultKey>> GetKeys(string keyName)
    {
        var keys = new List<KeyVaultKey>();

        await foreach (var version in client.GetPropertiesOfKeyVersionsAsync(keyName))
        {
            if (version.Enabled == false || (version.ExpiresOn.HasValue && version.ExpiresOn <= DateTimeOffset.UtcNow))
                continue;
            var key = await client.GetKeyAsync(keyName, version.Version);

            keys.Add(key);
        }

        return keys;
    }
}
