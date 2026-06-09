namespace TrueShop.Api.Common;

/// <summary>Contrato de cada "slice" vertical: registra su(s) ruta(s) en el pipeline.</summary>
public interface IEndpoint
{
    void Map(IEndpointRouteBuilder app);
}
