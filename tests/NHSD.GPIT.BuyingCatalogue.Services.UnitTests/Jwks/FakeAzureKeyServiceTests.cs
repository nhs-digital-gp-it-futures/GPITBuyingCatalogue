using System.Threading.Tasks;
using FluentAssertions;
using NHSD.GPIT.BuyingCatalogue.Services.Jwks;
using Xunit;

namespace NHSD.GPIT.BuyingCatalogue.Services.UnitTests.Jwks;

public static class FakeAzureKeyServiceTests
{
    [Theory]
    [InlineData("signing-key")]
    [InlineData(null)]
    public static async Task GetKeys_ReturnsEmptyList(string keyName)
    {
        var service = new FakeAzureKeyService();

        var result = await service.GetKeys(keyName);

        result.Should().NotBeNull().And.BeEmpty();
    }
}
