using System.ComponentModel.DataAnnotations;

namespace OrderApi.DTOs;

/// <summary>Request data for creating an order.</summary>
public sealed record CreateOrderRequest
{
    [Range(1, int.MaxValue)]
    public int CustomerId { get; init; }

    [Range(1, int.MaxValue)]
    public int ProductId { get; init; }

    [Range(1, 500)]
    public int Quantity { get; init; }

    [Range(typeof(decimal), "0.01", "100000")]
    public decimal UnitPrice { get; init; }

    [MaxLength(40)]
    public string? DiscountCode { get; init; }

    [Required, MinLength(8), MaxLength(250)]
    public required string ShippingAddress { get; init; }
}
