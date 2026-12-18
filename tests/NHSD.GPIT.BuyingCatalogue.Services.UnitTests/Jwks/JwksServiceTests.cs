using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Threading.Tasks;
using Azure.Security.KeyVault.Keys;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Internal;
using Microsoft.Extensions.Options;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Jwks;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Models.Jwks;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Storage;
using NHSD.GPIT.BuyingCatalogue.Services.Jwks;
using NSubstitute;
using Xunit;

namespace NHSD.GPIT.BuyingCatalogue.Services.UnitTests.Jwks;

public sealed class JwksServiceTests : IDisposable
{
    private readonly IAzureKeyService azureKeyService = Substitute.For<IAzureKeyService>();
    private readonly AzureSettings settings = new() { VaultName = "test-vault", KeyName = "signing-key" };
    private readonly ISystemClock clock = Substitute.For<ISystemClock>();
    private readonly MemoryCache cache;
    private readonly JwksService service;

    public JwksServiceTests()
    {
        clock.UtcNow.Returns(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
        cache = new MemoryCache(new MemoryCacheOptions { Clock = clock });
        service = new JwksService(azureKeyService, Options.Create(settings), cache);
        azureKeyService.GetKeys(settings.KeyName).Returns(new List<KeyVaultKey>());
    }

    [Fact]
    public void Constructor_NullAzureKeyService_Throws()
    {
        var act = () => new JwksService(null, Options.Create(settings), cache);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public async Task GetJwks_Keys_ReturnsPublicSigningKeysWithBase64UrlCoordinates()
    {
        var firstKey = CreateKey("version-1", [0], [1]);
        var secondKey = CreateKey("version-2", [2], [3]);
        azureKeyService.GetKeys(settings.KeyName).Returns(new List<KeyVaultKey> { firstKey, secondKey });

        var result = await service.GetJwks();

        result.Keys.Should().BeEquivalentTo(
        [
            new Jwk { Kid = firstKey.Key.Id, Kty = "EC", Crv = "P-256", Alg = "ES256", Use = "sig", X = Base64Url.EncodeToString(firstKey.Key.X), Y = Base64Url.EncodeToString(firstKey.Key.Y) },
            new Jwk { Kid = secondKey.Key.Id, Kty = "EC", Crv = "P-256", Alg = "ES256", Use = "sig", X = Base64Url.EncodeToString(secondKey.Key.X), Y = Base64Url.EncodeToString(secondKey.Key.Y) },
        ]);
        await azureKeyService.Received(1).GetKeys(settings.KeyName);
    }

    [Fact]
    public async Task GetJwks_NoKeys_ReturnsEmptyKeySet()
    {
        var result = await service.GetJwks();

        result.Keys.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public async Task GetJwks_NullKeys_ThrowsArgumentNullException()
    {
        azureKeyService.GetKeys(settings.KeyName).Returns((IList<KeyVaultKey>)null);
        var act = () => service.GetJwks();

        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task GetJwks_BeforeOneHour_ReusesCachedResponseAcrossServiceInstances()
    {
        var first = await service.GetJwks();
        clock.UtcNow.Returns(clock.UtcNow.AddMinutes(59));
        var otherService = new JwksService(azureKeyService, Options.Create(settings), cache);

        var second = await otherService.GetJwks();

        second.Should().BeSameAs(first);
        await azureKeyService.Received(1).GetKeys(settings.KeyName);
    }

    [Fact]
    public async Task GetJwks_OneHourAfterFirstRequest_RefreshesKeys()
    {
        var originalKeys = new List<KeyVaultKey> { CreateKey("version-1", [0], [1]) };
        var rotatedKey = CreateKey("version-2", [2], [3]);
        azureKeyService.GetKeys(settings.KeyName).Returns(originalKeys, new List<KeyVaultKey> { rotatedKey });
        var first = await service.GetJwks();
        clock.UtcNow.Returns(clock.UtcNow.AddMinutes(59));
        var second = await service.GetJwks();
        clock.UtcNow.Returns(clock.UtcNow.AddMinutes(1));

        var refreshed = await service.GetJwks();

        first.Should().BeSameAs(second);
        refreshed.Should().NotBeSameAs(first);
        refreshed.Keys.Should().ContainSingle().Which.Kid.Should().Be(rotatedKey.Key.Id);
        await azureKeyService.Received(2).GetKeys(settings.KeyName);
    }

    [Theory]
    [InlineData("other-vault", "signing-key")]
    [InlineData("test-vault", "other-key")]
    public async Task GetJwks_DifferentVaultOrKey_DoesNotShareCachedResponse(string vaultName, string keyName)
    {
        var first = await service.GetJwks();
        var otherSettings = new AzureSettings { VaultName = vaultName, KeyName = keyName };
        var otherAzureKeyService = Substitute.For<IAzureKeyService>();
        var key = CreateKey("other-version", [2], [3]);
        otherAzureKeyService.GetKeys(keyName).Returns(new List<KeyVaultKey> { key });
        var otherService = new JwksService(otherAzureKeyService, Options.Create(otherSettings), cache);

        var result = await otherService.GetJwks();

        result.Should().NotBeSameAs(first);
        result.Keys.Should().ContainSingle().Which.Kid.Should().Be(key.Key.Id);
        await otherAzureKeyService.Received(1).GetKeys(keyName);
    }

    public void Dispose()
    {
        cache.Dispose();
    }

    private static KeyVaultKey CreateKey(string id, byte[] x, byte[] y)
    {
        return KeyModelFactory.KeyVaultKey(
            new KeyProperties(id),
            KeyModelFactory.JsonWebKey(KeyType.Ec, id: id, curveName: KeyCurveName.P256, x: x, y: y));
    }
}
