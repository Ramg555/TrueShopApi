using TrueShop.Api.Domain.Entities;

namespace TrueShop.Api.Features.Products;

internal static class ProductQueries
{
    /// <summary>Proyección reutilizable de Product a ProductResponse (traducible a SQL por EF).</summary>
    public static IQueryable<ProductResponse> ToResponse(this IQueryable<Product> query) =>
        query.Select(p => new ProductResponse(
            p.Id,
            p.Name,
            p.Slug,
            p.Description,
            p.Price,
            p.Brand,
            p.Material,
            p.ImageUrl,
            p.IsActive,
            p.CategoryId,
            p.Category.Name,
            p.Variants
                .OrderBy(v => v.Color).ThenBy(v => v.Size)
                .Select(v => new VariantResponse(v.Id, v.Size, v.Color, v.Sku, v.StockQuantity))
                .ToList()));
}
