using System.Collections.Generic;

namespace NHSD.GPIT.BuyingCatalogue.ServiceContracts.Models.Jwks;

public class JwksResponse
{
    public List<Jwk> Keys { get; init; }
}
