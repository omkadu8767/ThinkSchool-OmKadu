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

    public async Task<Collection?> GetByIdAsync(int id)
    {
        return await _context.Collections
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AddAsync(Collection collection)
    {
        await _context.Collections.AddAsync(collection);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine("DATABASE ERROR:");
            Console.WriteLine(ex.ToString());

            throw;
        }
    }
    public async Task UpdateAsync(Collection collection)
    {
        // The collection is already tracked when loaded using GetByIdAsync.
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Collection collection)
    {
        _context.Collections.Remove(collection);
        await _context.SaveChangesAsync();
    }
}