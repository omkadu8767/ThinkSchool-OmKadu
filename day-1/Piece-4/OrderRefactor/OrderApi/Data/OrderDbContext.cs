using Microsoft.EntityFrameworkCore;
using OrderApi.Models;

namespace OrderApi.Data;

public sealed class OrderDbContext(DbContextOptions<OrderDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .Property(product => product.Version)
            .IsConcurrencyToken();
    }
}

public static class OrderDbInitializer
{
    public static async Task InitializeAsync(OrderDbContext db, CancellationToken cancellationToken = default)
    {
        await db.Database.EnsureCreatedAsync(cancellationToken);

        if (!await db.Customers.AnyAsync(cancellationToken))
        {
            db.Customers.AddRange(
                new Customer
                {
                    Id = 1,
                    Name = "Morgan Lee",
                    Email = "morgan@example.test",
                    IsActive = true,
                    LoyaltyLevel = "Gold",
                    CreatedAt = DateTimeOffset.UtcNow.AddYears(-3)
                },
                new Customer
                {
                    Id = 2,
                    Name = "Taylor Smith",
                    Email = "taylor@example.test",
                    IsActive = true,
                    LoyaltyLevel = "Standard",
                    CreatedAt = DateTimeOffset.UtcNow.AddMonths(-8)
                },
                new Customer
                {
                    Id = 3,
                    Name = "Jordan Patel",
                    Email = "jordan@example.test",
                    IsActive = false,
                    LoyaltyLevel = "Standard",
                    CreatedAt = DateTimeOffset.UtcNow.AddMonths(-2)
                });
        }

        if (!await db.Products.AnyAsync(cancellationToken))
        {
            db.Products.AddRange(
                new Product { Id = 1, Name = "Wireless Headphones", Sku = "AUD-100", Stock = 12, Price = 79.99m, IsActive = true },
                new Product { Id = 2, Name = "USB-C Charger", Sku = "PWR-220", Stock = 35, Price = 24.50m, IsActive = true },
                new Product { Id = 3, Name = "Desk Lamp", Sku = "HOME-310", Stock = 7, Price = 42.00m, IsActive = true },
                new Product { Id = 4, Name = "Old Keyboard", Sku = "PC-099", Stock = 20, Price = 19.99m, IsActive = false });
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
