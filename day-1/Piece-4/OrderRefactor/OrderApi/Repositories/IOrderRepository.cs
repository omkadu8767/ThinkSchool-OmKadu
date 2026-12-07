using OrderApi.Models;

namespace OrderApi.Repositories;

public interface IOrderRepository
{
    Task<Customer?> GetCustomerAsync(int customerId, CancellationToken cancellationToken);
    Task<Product?> GetProductAsync(int productId, CancellationToken cancellationToken);
    Task<bool> SaveOrderAsync(Order order, CancellationToken cancellationToken);
}
