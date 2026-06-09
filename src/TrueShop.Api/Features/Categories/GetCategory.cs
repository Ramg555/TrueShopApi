using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Categories;

public sealed class GetCategory : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/categories/{id:int}", Handle)
           .WithTags("Categories")
           .WithSummary("Obtiene una categoría por su Id.")
           .AllowAnonymous();

    private static async Task<IResult> Handle(int id, TrueShopDbContext db)
    {
        var category = await db.Categories.AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Slug, c.Description))
            .FirstOrDefaultAsync();

        return category is null
            ? Results.Problem(title: "Categoría no encontrada", detail: $"No existe una categoría con id {id}.", statusCode: 404)
            : Results.Ok(category);
    }
}
