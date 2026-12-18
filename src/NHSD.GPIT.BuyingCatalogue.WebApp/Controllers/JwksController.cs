using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Jwks;

namespace NHSD.GPIT.BuyingCatalogue.WebApp.Controllers;

[ApiController]
[AllowAnonymous]
[Route(".well-known/jwks.json")]
public sealed class JwksController(IJwksService jwksService) : ControllerBase
{
    [HttpGet]
    [Produces("application/json")]
    [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> GetJwks()
    {
        return Ok(await jwksService.GetJwks());
    }
}
