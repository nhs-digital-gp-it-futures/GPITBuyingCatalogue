namespace NHSD.GPIT.BuyingCatalogue.ServiceContracts.Models.Jwks;

public class Jwk
{
    public string Kty { get; init; }

    public string Kid { get; init; }

    public string X { get; init; }

    public string Y { get; init; }

    public string Alg { get; init; }

    public string Use { get; init; }

    public string Crv { get; init; }
}
