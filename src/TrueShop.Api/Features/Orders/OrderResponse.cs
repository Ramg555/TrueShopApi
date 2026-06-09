namespace TrueShop.Api.Features.Orders;

public record OrderItemResponse(
    int ProductVariantId,
    string ProductName,
    string Size,
    string Color,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

public record OrderResponse(
    int Id,
    string Status,
    decimal Total,
    DateTime CreatedAt,
    string ShippingFullName,
    string ShippingAddressLine,
    string ShippingCity,
    string ShippingState,
    string ShippingZipCode,
    string ShippingPhone,
    IReadOnlyList<OrderItemResponse> Items);
