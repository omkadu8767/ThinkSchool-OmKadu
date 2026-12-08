using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OrderApi.Data;
using OrderApi.DTOs;
using Xunit;

namespace OrderApi.Tests;

public sealed class OrderApiIntegrationTests
{
    [Fact]
    public async Task PostOrders_CreatesOrderAndReturnsCreatedResponse()
    {
        using var factory = new OrderApiFactory();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/orders",
            new CreateOrderRequest
            {
                CustomerId = 1,
                ProductId = 1,
                Quantity = 1,
                UnitPrice = 79.99m,
                DiscountCode = "SAVE10",
                ShippingAddress = "123 Main Street, OR"
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var order = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(order);
        Assert.Equal(11, order.StockRemaining);
        Assert.Equal(7.999m, order.DiscountAmount);
    }

    [Fact]
    public async Task PostOrders_ReturnsBadRequestForInvalidQuantity()
    {
        using var factory = new OrderApiFactory();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/orders",
            new CreateOrderRequest
            {
                CustomerId = 1,
                ProductId = 1,
                Quantity = 0,
                UnitPrice = 79.99m,
                ShippingAddress = "123 Main Street, OR"
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostOrders_ReturnsBadRequestWhenQuantityExceedsStock()
    {
        using var factory = new OrderApiFactory();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/orders",
            new CreateOrderRequest
            {
                CustomerId = 1,
                ProductId = 1,
                Quantity = 13,
                UnitPrice = 79.99m,
                ShippingAddress = "123 Main Street, OR"
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostOrders_ReturnsNotFoundForMissingCustomer()
    {
        using var factory = new OrderApiFactory();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/orders",
            new CreateOrderRequest
            {
                CustomerId = 999,
                ProductId = 1,
                Quantity = 1,
                UnitPrice = 79.99m,
                ShippingAddress = "123 Main Street, OR"
            });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostOrders_ReturnsNotFoundForMissingProduct()
    {
        using var factory = new OrderApiFactory();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/orders",
            new CreateOrderRequest
            {
                CustomerId = 1,
                ProductId = 999,
                Quantity = 1,
                UnitPrice = 79.99m,
                ShippingAddress = "123 Main Street, OR"
            });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private sealed class OrderApiFactory : WebApplicationFactory<Program>
    {
        private readonly SqliteConnection _connection = new("Data Source=:memory:");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            _connection.Open();
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<OrderDbContext>>();
                services.RemoveAll<OrderDbContext>();
                services.AddDbContext<OrderDbContext>(options => options.UseSqlite(_connection));
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _connection.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
