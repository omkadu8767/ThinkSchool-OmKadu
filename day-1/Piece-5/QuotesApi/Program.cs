
using Microsoft.EntityFrameworkCore;
using QuotesApi.Data;
using QuotesApi.Endpoints;
using QuotesApi.Extensions;
using QuotesApi.Middleware;

var builder = WebApplication.CreateBuilder(args); //1 init. the app

// Register database and repository services
builder.Services.AddInfrastructure(builder.Configuration); //2 reg. SQLite and repo

var app = builder.Build(); //3 create app

// Handle unexpected exceptions
app.UseMiddleware<ExceptionHandlingMiddleware>(); //4 reg exception handling midd.

// Create database automatically if it doesn't exist
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<QuotesDbContext>();

    // Create the database if it doesn't exist.
    db.Database.EnsureCreated();

    // Add Collections table if it doesn't exist.
    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "Collections" (
            "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
            "Name" TEXT NOT NULL,
            "OwnerId" INTEGER NOT NULL
        );
        """);

    // Add CollectionItems table if it doesn't exist.
    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "CollectionItems" (
            "CollectionId" INTEGER NOT NULL,
            "QuoteId" INTEGER NOT NULL,
            "AddedAt" TEXT NOT NULL,
            PRIMARY KEY ("CollectionId", "QuoteId"),
            FOREIGN KEY ("CollectionId")
                REFERENCES "Collections" ("Id")
                ON DELETE CASCADE
        );
        """);
}
// Register API endpoints
app.MapQuoteEndpoints(); //6 reg. endpoints
app.MapCollectionEndpoints();

app.Run();//7 start server
