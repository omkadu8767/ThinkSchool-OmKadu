namespace OrderApi.Models;

public sealed class Customer
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public bool IsActive { get; set; }
    public required string LoyaltyLevel { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
