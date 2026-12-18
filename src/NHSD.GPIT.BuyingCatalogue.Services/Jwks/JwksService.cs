using System;
using System.Buffers.Text;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Jwks;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Models.Jwks;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Storage;

namespace NHSD.GPIT.BuyingCatalogue.Services.Jwks;

public class JwksService(
    IAzureKeyService azureKeyService,
    IOptions<AzureSettings> options,
    IMemoryCache cache) : IJwksService
{
    private readonly IAzureKeyService azureKeyService = azureKeyService ?? throw new ArgumentException(nameof(azureKeyService));

    public Task<JwksResponse> GetJwks()
    {
        var settings = options.Value;
        var cacheKey = $"jwks:{settings.VaultName}:{settings.KeyName}";

        return cache.GetOrCreateAsync(
            cacheKey,
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);

                var keys = await azureKeyService.GetKeys(settings.KeyName);

                ArgumentNullException.ThrowIfNull(keys);

                return new JwksResponse
                {
                    Keys = keys.Select(key => new Jwk
                        {
                            Kid = key.Key.Id,
                            Kty = "EC",
                            Crv = "P-256",
                            Alg = "ES256",
                            Use = "sig",
                            X = Base64Url.EncodeToString(key.Key.X),
                            Y = Base64Url.EncodeToString(key.Key.Y),
                        }).ToList(),
                };
            });
    }
}
