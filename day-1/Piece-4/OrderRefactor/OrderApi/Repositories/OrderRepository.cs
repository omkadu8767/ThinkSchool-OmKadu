using Microsoft.EntityFrameworkCore;
using OrderApi.Data;
using OrderApi.Models;

namespace OrderApi.Repositories;

public sealed class OrderRepository(
    OrderDbContext db,
    ILogger<OrderRepository> logger) : IOrderRepository
{
    public Task<Customer?> GetCustomerAsync(int customerId, CancellationToken cancellationToken)
    {
        return db.Customers.FirstOrDefaultAsync(
            customer => customer.Id == customerId,
            cancellationToken);
    }

    public Task<Product?> GetProductAsync(int productId, CancellationToken cancellationToken)
    {
        return db.Products.FirstOrDefaultAsync(
            product => product.Id == productId,
            cancellationToken);
    }

    public async Task<bool> SaveOrderAsync(Order order, CancellationToken cancellationToken)
    {
        db.Orders.Add(order);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException exception)
        {
            logger.LogWarning(
                exception,
                "Inventory changed before order for product {ProductId} could be saved",
                order.ProductId);
            return false;
        }
    }
}
