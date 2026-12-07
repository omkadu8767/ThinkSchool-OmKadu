// DbContext is the bridge between C# application and database.
using Microsoft.EntityFrameworkCore;
using QuotesApi.Models;

namespace QuotesApi.Data;

public class QuotesDbContext : DbContext
{
    public QuotesDbContext(DbContextOptions<QuotesDbContext> options) //DI base=DbContextOptions
        : base(options)
    {
    }

    public DbSet<Quote> Quotes => Set<Quote>();
}
