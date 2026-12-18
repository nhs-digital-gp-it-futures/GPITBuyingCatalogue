using System.Threading.Tasks;
using NHSD.GPIT.BuyingCatalogue.ServiceContracts.Models.Jwks;

namespace NHSD.GPIT.BuyingCatalogue.ServiceContracts.Jwks;

public interface IJwksService
{
    Task<JwksResponse> GetJwks();
}
