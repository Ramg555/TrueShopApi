using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Categories;

public sealed class UpdateCategory : IEndpoint
{
    public record Request(string Name, string? Description);

    public void Map(IEndpointRouteBuilder app) =>
        app.MapPut("/categories/{id:int}", Handle)
           .WithTags("Categories")
           .WithSummary("Actualiza una categoría (solo Admin).")
           .RequireAuthorization("AdminOnly");

    private static async Task<IResult> Handle(int id, Request request, TrueShopDbContext db)
    {
        var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
            return Results.Problem(title: "Categoría no encontrada", detail: $"No existe una categoría con id {id}.", statusCode: 404);

        if (string.IsNullOrWhiteSpace(request.Name))
            return Results.Problem(title: "Nombre requerido", detail: "El nombre de la categoría es obligatorio.", statusCode: 400);

        var name = request.Name.Trim();
        var slug = Slug.Create(name);

        if (await db.Categories.AnyAsync(c => c.Slug == slug && c.Id != id))
            return Results.Problem(title: "Categoría duplicada", detail: $"Ya existe otra categoría '{name}'.", statusCode: 409);

        category.Name = name;
        category.Slug = slug;
        category.Description = request.Description?.Trim();
        await db.SaveChangesAsync();

        return Results.Ok(new CategoryResponse(category.Id, category.Name, category.Slug, category.Description));
    }
}
