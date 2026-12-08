using QuotesApi.Models;

namespace QuotesApi.Repositories;

public interface ICollectionRepository
{
    Task<Collection?> GetByIdAsync(int id);

    Task AddAsync(Collection collection);

    Task UpdateAsync(Collection collection);

    Task DeleteAsync(Collection collection);
}