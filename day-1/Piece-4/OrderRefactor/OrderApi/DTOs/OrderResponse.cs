namespace OrderApi.DTOs;

/// <summary>Order details returned after an order is created.</summary>
public sealed record OrderResponse(
    int OrderId,
    int CustomerId,
    string CustomerName,
    int ProductId,
    string ProductName,
    string Sku,
    int Quantity,
    decimal UnitPrice,
    decimal SubTotal,
    string DiscountCode,
    decimal DiscountAmount,
    decimal TaxRate,
    decimal TaxAmount,
    decimal ShippingAmount,
    decimal Total,
    int StockRemaining,
    string Status,
    DateTimeOffset CreatedAt);
