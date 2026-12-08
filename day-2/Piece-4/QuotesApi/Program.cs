
using Microsoft.EntityFrameworkCore;
using QuotesApi.Data;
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

    db.Database.EnsureCreated(); //5 create tables if not

    // Older databases have a Quotes table without the IsDeleted column
    // (EnsureCreated does not change existing tables), so add it once.
    var hasIsDeleted = db.Database
        .SqlQueryRaw<int>("""
            SELECT COUNT(*) AS "Value"
            FROM pragma_table_info('Quotes')
            WHERE name = 'IsDeleted'
            """)
        .AsEnumerable()
        .First() > 0;

    if (!hasIsDeleted)
    {
        db.Database.ExecuteSqlRaw("""
            ALTER TABLE "Quotes" ADD COLUMN "IsDeleted" INTEGER NOT NULL DEFAULT 0;
            """);
    }
}

// Register API endpoints
app.MapQuoteEndpoints(); //6 reg. endpoints

app.Run();//7 start server
