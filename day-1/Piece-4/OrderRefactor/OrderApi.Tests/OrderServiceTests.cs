using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using OrderApi.Data;
using OrderApi.DTOs;
using OrderApi.Models;
using OrderApi.Repositories;
using OrderApi.Services;
using Xunit;

namespace OrderApi.Tests;

public sealed class OrderServiceTests
{
    [Fact]
    public async Task CreateAsync_AppliesSaveTenDiscountAndUpdatesInventory()
    {
        var fixture = await CreateServiceAsync();
        await using var connection = fixture.Connection;
        await using var db = fixture.Db;

        var result = await fixture.Service.CreateAsync(
            Request(quantity: 2, discountCode: "save10"),
            CancellationToken.None);

        Assert.NotNull(result.Response);
        Assert.Equal(20m, result.Response.DiscountAmount);
        Assert.Equal(200m, result.Response.SubTotal);
        Assert.Equal(180m, result.Response.Total);
        Assert.Equal(8, result.Response.StockRemaining);
        Assert.Equal(8, (await db.Products.AsNoTracking().SingleAsync()).Stock);
        Assert.Equal(1, await db.Orders.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_RejectsQuantityAboveAvailableStock()
    {
        var fixture = await CreateServiceAsync(stock: 2);
        await using var connection = fixture.Connection;
        await using var db = fixture.Db;

        var result = await fixture.Service.CreateAsync(
            Request(quantity: 3),
            CancellationToken.None);

        Assert.Equal(OrderFailure.InsufficientStock, result.Failure);
        Assert.Equal(2, (await db.Products.AsNoTracking().SingleAsync()).Stock);
        Assert.Equal(0, await db.Orders.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_ReturnsNotFoundForMissingProduct()
    {
        var fixture = await CreateServiceAsync();
        await using var connection = fixture.Connection;
        await using var db = fixture.Db;

        var result = await fixture.Service.CreateAsync(
            Request(productId: 999),
            CancellationToken.None);

        Assert.Equal(OrderFailure.ProductNotFound, result.Failure);
        Assert.Null(result.Response);
    }

    [Fact]
    public async Task CreateAsync_RejectsInvalidQuantity()
    {
        var fixture = await CreateServiceAsync();
        await using var connection = fixture.Connection;
        await using var db = fixture.Db;

        var result = await fixture.Service.CreateAsync(
            Request(quantity: 0),
            CancellationToken.None);

        Assert.Equal(OrderFailure.InvalidRequest, result.Failure);
        Assert.Equal(0, await db.Orders.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_AppliesVipDiscountToGoldCustomer()
    {
        var fixture = await CreateServiceAsync(loyaltyLevel: "Gold");
        await using var connection = fixture.Connection;
        await using var db = fixture.Db;

        var result = await fixture.Service.CreateAsync(
            Request(quantity: 1, discountCode: "VIP25"),
            CancellationToken.None);

        Assert.NotNull(result.Response);
        Assert.Equal(25m, result.Response.DiscountAmount);
        Assert.Equal(80.99m, result.Response.Total);
    }

    private static CreateOrderRequest Request(
        int customerId = 1,
        int productId = 1,
        int quantity = 1,
        string? discountCode = null) =>
        new()
        {
            CustomerId = customerId,
            ProductId = productId,
            Quantity = quantity,
            UnitPrice = 100m,
            DiscountCode = discountCode,
            ShippingAddress = "123 Main Street, OR"
        };

    private static async Task<(OrderService Service, OrderDbContext Db, SqliteConnection Connection)>
        CreateServiceAsync(int stock = 10, string loyaltyLevel = "Standard")
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<OrderDbContext>()
            .UseSqlite(connection)
            .Options;
        var db = new OrderDbContext(options);
        await db.Database.EnsureCreatedAsync();
        db.Customers.Add(new Customer
        {
            Id = 1,
            Name = "Alex Customer",
            Email = "alex@example.test",
            IsActive = true,
            LoyaltyLevel = loyaltyLevel,
            CreatedAt = DateTimeOffset.UtcNow.AddYears(-2)
        });
        db.Products.Add(new Product
        {
            Id = 1,
            Name = "Test product",
            Sku = "TEST-1",
            Stock = stock,
            Price = 100m,
            IsActive = true
        });
        await db.SaveChangesAsync();

        var repository = new OrderRepository(db, NullLogger<OrderRepository>.Instance);
        return (new OrderService(repository), db, connection);
    }
}
