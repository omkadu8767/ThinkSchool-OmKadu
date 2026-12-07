namespace OrderApi.Models;

public sealed class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Sku { get; set; }
    public int Stock { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? LastOrderedByCustomerId { get; set; }
    public int Version { get; set; }
}
