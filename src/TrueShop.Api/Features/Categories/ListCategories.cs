using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Categories;

public sealed class ListCategories : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/categories", Handle)
           .WithTags("Categories")
           .WithSummary("Lista todas las categorías.")
           .AllowAnonymous();

    private static async Task<IResult> Handle(TrueShopDbContext db)
    {
        var categories = await db.Categories.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Slug, c.Description))
            .ToListAsync();

        return Results.Ok(categories);
    }
}
