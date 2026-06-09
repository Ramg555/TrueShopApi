using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Products;

public sealed class UpdateProduct : IEndpoint
{
    public record Request(
        string Name,
        string Description,
        decimal Price,
        string Brand,
        string Material,
        string ImageUrl,
        int CategoryId,
        bool IsActive);

    public void Map(IEndpointRouteBuilder app) =>
        app.MapPut("/products/{id:int}", Handle)
           .WithTags("Products")
           .WithSummary("Actualiza los datos de un producto (solo Admin).")
           .RequireAuthorization("AdminOnly");

    private static async Task<IResult> Handle(int id, Request request, TrueShopDbContext db)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
            return Results.Problem(title: "Producto no encontrado", detail: $"No existe un producto con id {id}.", statusCode: 404);

        if (string.IsNullOrWhiteSpace(request.Name))
            return Results.Problem(title: "Nombre requerido", detail: "El nombre del producto es obligatorio.", statusCode: 400);

        if (request.Price <= 0)
            return Results.Problem(title: "Precio inválido", detail: "El precio debe ser mayor a 0.", statusCode: 400);

        if (!await db.Categories.AnyAsync(c => c.Id == request.CategoryId))
            return Results.Problem(title: "Categoría no existe", detail: $"No existe una categoría con id {request.CategoryId}.", statusCode: 400);

        product.Name = request.Name.Trim();
        product.Description = request.Description?.Trim() ?? string.Empty;
        product.Price = request.Price;
        product.Brand = request.Brand?.Trim() ?? string.Empty;
        product.Material = request.Material?.Trim() ?? string.Empty;
        product.ImageUrl = request.ImageUrl?.Trim() ?? string.Empty;
        product.CategoryId = request.CategoryId;
        product.IsActive = request.IsActive;
        product.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        var response = await db.Products.AsNoTracking().Where(p => p.Id == id).ToResponse().FirstAsync();
        return Results.Ok(response);
    }
}
