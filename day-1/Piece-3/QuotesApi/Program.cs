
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
}

// Register API endpoints
app.MapQuoteEndpoints(); //6 reg. endpoints

app.Run();//7 start server
