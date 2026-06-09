using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Products;

public sealed class GetProduct : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/products/{id:int}", Handle)
           .WithTags("Products")
           .WithSummary("Obtiene un producto por su Id, con sus variantes.")
           .AllowAnonymous();

    private static async Task<IResult> Handle(int id, TrueShopDbContext db)
    {
        var product = await db.Products.AsNoTracking()
            .Where(p => p.Id == id)
            .ToResponse()
            .FirstOrDefaultAsync();

        return product is null
            ? Results.Problem(title: "Producto no encontrado", detail: $"No existe un producto con id {id}.", statusCode: 404)
            : Results.Ok(product);
    }
}
