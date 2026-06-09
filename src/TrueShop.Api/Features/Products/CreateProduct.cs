using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;
using TrueShop.Api.Domain.Entities;

namespace TrueShop.Api.Features.Products;

public sealed class CreateProduct : IEndpoint
{
    public record VariantInput(string Size, string Color, int StockQuantity);

    public record Request(
        string Name,
        string Description,
        decimal Price,
        string Brand,
        string Material,
        string ImageUrl,
        int CategoryId,
        List<VariantInput> Variants);

    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/products", Handle)
           .WithTags("Products")
           .WithSummary("Crea un producto con sus variantes (solo Admin).")
           .RequireAuthorization("AdminOnly");

    private static async Task<IResult> Handle(Request request, TrueShopDbContext db)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Results.Problem(title: "Nombre requerido", detail: "El nombre del producto es obligatorio.", statusCode: 400);

        if (request.Price <= 0)
            return Results.Problem(title: "Precio inválido", detail: "El precio debe ser mayor a 0.", statusCode: 400);

        if (!await db.Categories.AnyAsync(c => c.Id == request.CategoryId))
            return Results.Problem(title: "Categoría no existe", detail: $"No existe una categoría con id {request.CategoryId}.", statusCode: 400);

        var name = request.Name.Trim();
        var baseSlug = Slug.Create(name);
        var slug = baseSlug;
        var suffix = 1;
        while (await db.Products.AnyAsync(p => p.Slug == slug))
            slug = $"{baseSlug}-{++suffix}";

        var variants = new List<ProductVariant>();
        var inputs = request.Variants ?? [];
        for (var i = 0; i < inputs.Count; i++)
        {
            var v = inputs[i];
            if (string.IsNullOrWhiteSpace(v.Size) || string.IsNullOrWhiteSpace(v.Color))
                return Results.Problem(title: "Variante inválida", detail: "Cada variante necesita talla y color.", statusCode: 400);

            var sizeVal = v.Size.Trim().ToUpperInvariant();
            var colorVal = v.Color.Trim();
            variants.Add(new ProductVariant
            {
                Size = sizeVal,
                Color = colorVal,
                StockQuantity = Math.Max(0, v.StockQuantity),
                Sku = $"{slug}-{Slug.Create(sizeVal)}-{Slug.Create(colorVal)}-{i + 1}"
            });
        }

        var product = new Product
        {
            Name = name,
            Slug = slug,
            Description = request.Description?.Trim() ?? string.Empty,
            Price = request.Price,
            Brand = request.Brand?.Trim() ?? string.Empty,
            Material = request.Material?.Trim() ?? string.Empty,
            ImageUrl = request.ImageUrl?.Trim() ?? string.Empty,
            CategoryId = request.CategoryId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Variants = variants
        };

        db.Products.Add(product);
        await db.SaveChangesAsync();

        var response = await db.Products.AsNoTracking().Where(p => p.Id == product.Id).ToResponse().FirstAsync();
        return Results.Created($"/api/products/{product.Id}", response);
    }
}
