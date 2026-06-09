namespace TrueShop.Api.Features.Cart;

public record CartItemResponse(
    int Id,
    int ProductVariantId,
    int ProductId,
    string ProductName,
    string Size,
    string Color,
    string ImageUrl,
    decimal UnitPrice,
    int Quantity,
    int AvailableStock,
    decimal LineTotal);

public record CartResponse(int Id, IReadOnlyList<CartItemResponse> Items, int TotalItems, decimal Total);
