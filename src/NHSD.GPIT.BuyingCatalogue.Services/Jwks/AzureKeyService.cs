using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Azure;
using Azure.Security.KeyVault.Keys;
using Microsoft.Extensions.Logging;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Jwks;

namespace NHSD.GPIT.BuyingCatalogue.Services.Jwks;

public class AzureKeyService(KeyClient client, ILogger<AzureKeyService> logger) : IAzureKeyService
{
    private readonly KeyClient client = client ?? throw new ArgumentException(nameof(client));
    private readonly ILogger<AzureKeyService> logger = logger ?? throw new ArgumentException(nameof(logger));

    public async Task<IList<KeyVaultKey>> GetKeys(string keyName)
    {
        var keys = new List<KeyVaultKey>();

        try
        {
            await foreach (var version in client.GetPropertiesOfKeyVersionsAsync(keyName))
            {
                if (version.Enabled == false
                    || (version.ExpiresOn.HasValue && version.ExpiresOn <= DateTimeOffset.UtcNow))
                    continue;
                var key = await client.GetKeyAsync(keyName, version.Version);

                keys.Add(key);
            }

            return keys;
        }
        catch (RequestFailedException ex)
        {
            logger.LogError(ex, "Request for key with name {KeyName} failed", keyName);

            return null;
        }
    }
}
