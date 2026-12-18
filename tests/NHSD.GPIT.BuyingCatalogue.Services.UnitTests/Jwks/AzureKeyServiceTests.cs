using System;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Security.KeyVault.Keys;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NHSD.GPIT.BuyingCatalogue.Services.Jwks;
using NSubstitute;
using Xunit;

namespace NHSD.GPIT.BuyingCatalogue.Services.UnitTests.Jwks;

public static class AzureKeyServiceTests
{
    private const string KeyName = "signing-key";

    [Fact]
    public static void Constructor_NullClient_Throws()
    {
        var logger = Substitute.For<ILogger<AzureKeyService>>();
        var act = () => new AzureKeyService(null, logger);

        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(true, null, true)]
    [InlineData(true, 1, true)]
    [InlineData(true, -1, false)]
    [InlineData(false, null, false)]
    [InlineData(false, 1, false)]
    [InlineData(false, -1, false)]
    [InlineData(null, null, true)]
    [InlineData(null, 1, true)]
    [InlineData(null, -1, false)]
    public static async Task GetKeys_FiltersDisabledAndExpiredVersions(
        bool? enabled,
        int? daysUntilExpiry,
        bool expected)
    {
        var client = Substitute.For<KeyClient>();
        var logger = Substitute.For<ILogger<AzureKeyService>>();
        var properties = CreateProperties("version-1");
        properties.Enabled = enabled;
        properties.ExpiresOn = daysUntilExpiry.HasValue
            ? DateTimeOffset.UtcNow.AddDays(daysUntilExpiry.Value)
            : null;
        var key = KeyModelFactory.KeyVaultKey(properties, KeyModelFactory.JsonWebKey(KeyType.Ec));

        client.GetPropertiesOfKeyVersionsAsync(KeyName).Returns(AsyncPageable<KeyProperties>.FromPages(
            [Page<KeyProperties>.FromValues([properties], null, Substitute.For<Response>())]));
        client.GetKeyAsync(KeyName, properties.Version).Returns(Response.FromValue(key, Substitute.For<Response>()));

        var service = new AzureKeyService(client, logger);

        var result = await service.GetKeys(KeyName);

        if (expected)
        {
            result.Count.Should().Be(1);
            result[0].Should().BeEquivalentTo(key);
        }
        else
        {
            result.Should().BeEmpty();
        }

        await client.Received(expected ? 1 : 0).GetKeyAsync(KeyName, properties.Version);
    }

    [Fact]
    public static async Task GetKeys_MultiplePages_ReturnsAllActiveVersions()
    {
        var client = Substitute.For<KeyClient>();
        var logger = Substitute.For<ILogger<AzureKeyService>>();
        var first = CreateProperties("version-1");
        var second = CreateProperties("disabled-version");
        second.Enabled = false;

        var firstKey = KeyModelFactory.KeyVaultKey(first, KeyModelFactory.JsonWebKey(KeyType.Ec));
        var secondKey = KeyModelFactory.KeyVaultKey(second, KeyModelFactory.JsonWebKey(KeyType.Ec));
        client.GetPropertiesOfKeyVersionsAsync(KeyName).Returns(AsyncPageable<KeyProperties>.FromPages(
        [
            Page<KeyProperties>.FromValues([first, second], null, Substitute.For<Response>()),
        ]));
        client.GetKeyAsync(KeyName, first.Version).Returns(Response.FromValue(firstKey, Substitute.For<Response>()));
        client.GetKeyAsync(KeyName, second.Version).Returns(Response.FromValue(secondKey, Substitute.For<Response>()));
        var service = new AzureKeyService(client, logger);

        var result = await service.GetKeys(KeyName);

        result.Should().Equal(firstKey);
        await client.Received(1).GetKeyAsync(KeyName, first.Version);
        await client.DidNotReceive().GetKeyAsync(KeyName, second.Version);
    }

    [Fact]
    public static async Task GetKeys_NoVersions_ReturnsEmptyList()
    {
        var client = Substitute.For<KeyClient>();
        var logger = Substitute.For<ILogger<AzureKeyService>>();
        client.GetPropertiesOfKeyVersionsAsync(KeyName).Returns(AsyncPageable<KeyProperties>.FromPages(
            [Page<KeyProperties>.FromValues([], null, Substitute.For<Response>())]));
        var service = new AzureKeyService(client, logger);

        var result = await service.GetKeys(KeyName);

        result.Should().BeEmpty();
        await client.DidNotReceive().GetKeyAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    private static KeyProperties CreateProperties(string version)
    {
        return new KeyProperties(new Uri($"https://test-vault.vault.azure.net/keys/{KeyName}/{version}"));
    }
}
