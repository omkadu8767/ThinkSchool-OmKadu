using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using QuotesApi.Middleware;
using QuotesApi.Repositories;
using QuotesApi.Tests.Fakes;

namespace QuotesApi.Tests;

/// <summary>
/// Boots the real API in memory, but swaps the repositories for fakes.
/// ExceptionHandlingMiddleware is only used as a "marker" type so the factory
/// can find the QuotesApi assembly (Program is internal).
/// </summary>
public sealed class QuotesApiFactory : WebApplicationFactory<ExceptionHandlingMiddleware>
{
    private readonly FakeCollectionRepository _collections;
    private readonly string _dbPath =
        Path.Combine(Path.GetTempPath(), $"quotes-tests-{Guid.NewGuid():N}.db");

    public QuotesApiFactory(FakeCollectionRepository collections)
    {
        _collections = collections;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Program.cs still creates tables at startup: point it at a throwaway file,
        // not the real quotes.db.
        builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_dbPath}");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ICollectionRepository>();
            services.AddSingleton<ICollectionRepository>(_collections);

            services.RemoveAll<IQuoteRepository>();
            services.AddSingleton<IQuoteRepository, FakeQuoteRepository>();
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing)
        {
            return;
        }

        try
        {
            SqliteConnection.ClearAllPools();
            File.Delete(_dbPath);
        }
        catch (IOException)
        {
            // Best effort: a leftover temp file is harmless.
        }
    }
}
