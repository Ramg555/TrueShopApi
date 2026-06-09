using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Categories;

public sealed class DeleteCategory : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapDelete("/categories/{id:int}", Handle)
           .WithTags("Categories")
           .WithSummary("Elimina una categoría sin productos (solo Admin).")
           .RequireAuthorization("AdminOnly");

    private static async Task<IResult> Handle(int id, TrueShopDbContext db)
    {
        var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
            return Results.Problem(title: "Categoría no encontrada", detail: $"No existe una categoría con id {id}.", statusCode: 404);

        if (await db.Products.AnyAsync(p => p.CategoryId == id))
            return Results.Problem(title: "Categoría con productos", detail: "No se puede eliminar una categoría que tiene productos asociados.", statusCode: 409);

        db.Categories.Remove(category);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }
}
