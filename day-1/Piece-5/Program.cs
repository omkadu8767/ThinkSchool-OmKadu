using Microsoft.EntityFrameworkCore;
using OrderApi.Controllers;
using OrderApi.Data;
using OrderApi.Repositories;
using OrderApi.Services;
using OrderApi.Services.Discounts;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("Orders") ?? "Data Source=orders.db"));
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
// Order matters: the first applicable strategy wins, so the code-less Gold rule goes last.
builder.Services.AddScoped<IDiscountStrategy, SaveTenDiscountStrategy>();
builder.Services.AddScoped<IDiscountStrategy, VipDiscountStrategy>();
builder.Services.AddScoped<IDiscountStrategy, WelcomeDiscountStrategy>();
builder.Services.AddScoped<IDiscountStrategy, GoldMemberDiscountStrategy>();
builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    await OrderDbInitializer.InitializeAsync(db);
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapOrderEndpoints();
app.MapGet("/", () => "Hello World!");

app.Run();

public partial class Program { }
