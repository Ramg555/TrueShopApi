using Microsoft.EntityFrameworkCore;
using TrueShop.Api.Common;
using TrueShop.Api.Database;

namespace TrueShop.Api.Features.Products;

public sealed class ListProducts : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/products", Handle)
           .WithTags("Products")
           .WithSummary("Lista productos activos con paginación, búsqueda, filtros y orden.")
           .AllowAnonymous();

    private static async Task<IResult> Handle(
        TrueShopDbContext db,
        string? search,
        int? categoryId,
        string? size,
        decimal? minPrice,
        decimal? maxPrice,
        string? sort,
        int page = 1,
        int pageSize = 12)
    {
        if (page < 1) page = 1;
        if (pageSize is < 1 or > 100) pageSize = 12;

        var query = db.Products.AsNoTracking().Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Description.Contains(term) || p.Brand.Contains(term));
        }

        if (categoryId is > 0)
            query = query.Where(p => p.CategoryId == categoryId);

        if (!string.IsNullOrWhiteSpace(size))
        {
            var s = size.Trim().ToUpperInvariant();
            query = query.Where(p => p.Variants.Any(v => v.Size == s && v.StockQuantity > 0));
        }

        if (minPrice is not null)
            query = query.Where(p => p.Price >= minPrice);

        if (maxPrice is not null)
            query = query.Where(p => p.Price <= maxPrice);

        query = sort switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "name" => query.OrderBy(p => p.Name),
            _ => query.OrderByDescending(p => p.CreatedAt) // "newest" por defecto
        };

        var total = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToResponse()
            .ToListAsync();

        return Results.Ok(new PagedResult<ProductResponse>
        {
            Page = page,
            PageSize = pageSize,
            TotalItems = total,
            Items = items
        });
    }
}
