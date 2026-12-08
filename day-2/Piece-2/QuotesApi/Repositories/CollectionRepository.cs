using Microsoft.EntityFrameworkCore;
using QuotesApi.Data;
using QuotesApi.Models;

namespace QuotesApi.Repositories;

public class CollectionRepository : ICollectionRepository
{
    private readonly QuotesDbContext _context;

    public CollectionRepository(QuotesDbContext context)
    {
        _context = context;
    }

    public async Task<Collection?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Collections
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task AddAsync(Collection collection, CancellationToken cancellationToken)
    {
        await _context.Collections.AddAsync(collection, cancellationToken);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            Console.WriteLine("DATABASE ERROR:");
            Console.WriteLine(ex.ToString());

            throw;
        }
    }
    public async Task UpdateAsync(Collection collection, CancellationToken cancellationToken)
    {
        // The collection is already tracked when loaded using GetByIdAsync.
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Collection collection, CancellationToken cancellationToken)
    {
        _context.Collections.Remove(collection);
        await _context.SaveChangesAsync(cancellationToken);
    }
}