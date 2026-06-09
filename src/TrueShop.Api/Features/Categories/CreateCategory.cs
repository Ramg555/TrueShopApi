using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;
using TrueShop.Api.Domain.Entities;

namespace TrueShop.Api.Features.Categories;

public sealed class CreateCategory : IEndpoint
{
    public record Request(string Name, string? Description);

    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/categories", Handle)
           .WithTags("Categories")
           .WithSummary("Crea una categoría (solo Admin).")
           .RequireAuthorization("AdminOnly");

    private static async Task<IResult> Handle(Request request, TrueShopDbContext db)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Results.Problem(title: "Nombre requerido", detail: "El nombre de la categoría es obligatorio.", statusCode: 400);

        var name = request.Name.Trim();
        var slug = Slug.Create(name);

        if (await db.Categories.AnyAsync(c => c.Slug == slug))
            return Results.Problem(title: "Categoría duplicada", detail: $"Ya existe una categoría '{name}'.", statusCode: 409);

        var category = new Category { Name = name, Slug = slug, Description = request.Description?.Trim() };
        db.Categories.Add(category);
        await db.SaveChangesAsync();

        var response = new CategoryResponse(category.Id, category.Name, category.Slug, category.Description);
        return Results.Created($"/api/categories/{category.Id}", response);
    }
}
