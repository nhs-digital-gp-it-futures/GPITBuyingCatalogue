using System.Threading.Tasks;
using AutoFixture.Xunit2;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Jwks;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Models.Jwks;
using NHSD.GPIT.BuyingCatalogue.WebApp.Controllers;
using Xunit;

namespace NHSD.GPIT.BuyingCatalogue.WebApp.UnitTests.Controllers;

public static class JwksControllerTests
{
    [Fact]
    public static void Class_IsAnonymousApiWithWellKnownRoute()
    {
        typeof(JwksController).Should().BeDecoratedWith<ApiControllerAttribute>();
        typeof(JwksController).Should().BeDecoratedWith<AllowAnonymousAttribute>();
        typeof(JwksController).Should().BeDecoratedWith<RouteAttribute>(a => a.Template == ".well-known/jwks.json");
    }

    [Fact]
    public static void GetJwks_IsJsonGetWithOneHourPublicCache()
    {
        var method = typeof(JwksController).GetMethod(nameof(JwksController.GetJwks));

        method.Should().BeDecoratedWith<HttpGetAttribute>();
        method.Should().BeDecoratedWith<ProducesAttribute>(a => a.ContentTypes.Contains("application/json"));
        method.Should().BeDecoratedWith<ResponseCacheAttribute>(a => a.Duration == 3600 && a.Location == ResponseCacheLocation.Any);
    }

    [Theory]
    [MockAutoData]
    public static async Task GetJwks_ReturnsOkWithServiceResponse(
        JwksResponse response,
        [Frozen] IJwksService jwksService,
        [NoAutoProperties] JwksController controller)
    {
        jwksService.GetJwks().Returns(response);

        var result = await controller.GetJwks();

        result.Should().BeOfType<OkObjectResult>().Which.Value.Should().BeEquivalentTo(response);
        await jwksService.Received(1).GetJwks();
    }

    [Theory]
    [MockAutoData]
    public static async Task GetJwks_NoKeys_ReturnsOkWithEmptyKeySet(
        [Frozen] IJwksService jwksService,
        [NoAutoProperties] JwksController controller)
    {
        var response = new JwksResponse { Keys = [] };
        jwksService.GetJwks().Returns(response);

        var result = await controller.GetJwks();

        result.Should().BeOfType<OkObjectResult>().Which.Value.Should().BeEquivalentTo(response);
    }
}
