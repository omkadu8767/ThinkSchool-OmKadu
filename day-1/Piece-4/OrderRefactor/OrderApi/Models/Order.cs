namespace OrderApi.Models;

public sealed class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public required string CustomerName { get; set; }
    public required string CustomerEmail { get; set; }
    public int ProductId { get; set; }
    public required string ProductName { get; set; }
    public required string ProductSku { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }
    public required string DiscountCode { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal ShippingAmount { get; set; }
    public decimal Total { get; set; }
    public required string ShippingAddress { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public required string Status { get; set; }
}
