namespace TrueShop.Api.Features.Products;

public record VariantResponse(int Id, string Size, string Color, string Sku, int StockQuantity);

public record ProductResponse(
    int Id,
    string Name,
    string Slug,
    string Description,
    decimal Price,
    string Brand,
    string Material,
    string ImageUrl,
    bool IsActive,
    int CategoryId,
    string CategoryName,
    IReadOnlyList<VariantResponse> Variants);
