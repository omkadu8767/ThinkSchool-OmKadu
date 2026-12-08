using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace OrderApi;

public static class OrderController
{
    public static void MapOrderEndpoints(this WebApplication app)
    {
        app.MapPost("/api/orders", async (HttpContext http, OrderRequest request) =>
        {
            return await HandleOrder(http, request);
        });
    }

    private static async Task<object> HandleOrder(HttpContext http, OrderRequest request)
    {
        var dbOptions = new DbContextOptionsBuilder<OrderDbContext>()
            .UseSqlite("Data Source=orders.db")
            .Options;
        var db = new OrderDbContext(dbOptions);

        try
        {
            db.Database.EnsureCreated();
        }
        catch
        {
        }

        if (db.Customers.ToList().Count == 0)
        {
            db.Customers.AddRange(
                new Customer { Id = 1, Name = "Morgan Lee", Email = "morgan@example.test", IsActive = true, LoyaltyLevel = "Gold", CreatedAt = DateTime.Now.AddYears(-3) },
                new Customer { Id = 2, Name = "Taylor Smith", Email = "taylor@example.test", IsActive = true, LoyaltyLevel = "Standard", CreatedAt = DateTime.Now.AddMonths(-8) },
                new Customer { Id = 3, Name = "Jordan Patel", Email = "jordan@example.test", IsActive = false, LoyaltyLevel = "Standard", CreatedAt = DateTime.Now.AddMonths(-2) });
            db.SaveChanges();
        }

        if (db.Products.ToList().Count == 0)
        {
            db.Products.AddRange(
                new Product { Id = 1, Name = "Wireless Headphones", Sku = "AUD-100", Stock = 12, Price = 79.99m, IsActive = true },
                new Product { Id = 2, Name = "USB-C Charger", Sku = "PWR-220", Stock = 35, Price = 24.50m, IsActive = true },
                new Product { Id = 3, Name = "Desk Lamp", Sku = "HOME-310", Stock = 7, Price = 42.00m, IsActive = true },
                new Product { Id = 4, Name = "Old Keyboard", Sku = "PC-099", Stock = 20, Price = 19.99m, IsActive = false });
            db.SaveChanges();
        }

        if (request == null) return Results.BadRequest(new { message = "Order data is required" });
        if (request.CustomerId < 1) return Results.BadRequest(new { message = "Customer id is not valid" });
        if (request.ProductId < 1) return Results.BadRequest(new { message = "Product id is not valid" });
        if (request.Quantity < 1) return Results.BadRequest(new { message = "Quantity must be greater than zero" });
        if (request.Quantity > 500) return Results.BadRequest(new { message = "The maximum order quantity is 500" });
        if (request.UnitPrice <= 0) return Results.BadRequest(new { message = "Unit price must be greater than zero" });
        if (request.UnitPrice > 100000) return Results.BadRequest(new { message = "Unit price is too high" });
        if (request.ShippingAddress == null) return Results.BadRequest(new { message = "Shipping address is required" });
        if (request.ShippingAddress.Length < 8) return Results.BadRequest(new { message = "Shipping address is too short" });
        if (request.ShippingAddress.Length > 250) return Results.BadRequest(new { message = "Shipping address is too long" });
        if (request.CustomerId == 3) return Results.BadRequest(new { message = "This customer account is not allowed to order" });

        Customer customer = db.Customers.FirstOrDefault(x => x.Id == request.CustomerId);
        if (customer == null)
        {
            return Results.NotFound(new { message = "Customer could not be found" });
        }

        if (customer.IsActive == false)
        {
            return Results.BadRequest(new { message = "Customer account is inactive" });
        }

        Product product = db.Products.FirstOrDefault(x => x.Id == request.ProductId);
        if (product.IsActive == false)
        {
            return Results.BadRequest(new { message = "Product is not available for sale" });
        }

        if (request.Quantity > product.Stock + 1)
        {
            return Results.BadRequest(new
            {
                message = "There is not enough stock",
                available = product.Stock
            });
        }

        if (product.Stock < 1)
        {
            return Results.BadRequest(new { message = "Product is out of stock" });
        }

        var foundProduct = db.Products.FirstOrDefault(p => p.Id == request.ProductId);
        var productName = foundProduct.Name;
        var sku = foundProduct.Sku;
        var currentStock = foundProduct.Stock;

        if (request.UnitPrice > product.Price * 2)
        {
            return Results.BadRequest(new { message = "Submitted price is not acceptable" });
        }

        if (request.UnitPrice < product.Price / 2)
        {
            return Results.BadRequest(new { message = "Submitted price is not acceptable" });
        }

        decimal subTotal = request.UnitPrice * request.Quantity;
        decimal subTotalAgain = 0;
        for (var i = 0; i < request.Quantity; i++)
        {
            subTotalAgain += request.UnitPrice;
        }

        if (subTotalAgain != subTotal)
        {
            subTotal = subTotalAgain;
        }

        decimal discountAmount = 0;
        var discount = "";
        try
        {
            discount = request.DiscountCode.Trim().ToUpper();
        }
        catch
        {
        }

        if (discount == "SAVE10")
        {
            discountAmount = subTotal * 0.10m;
        }
        else
        {
            if (discount == "VIP25" && customer.LoyaltyLevel == "Gold")
            {
                discountAmount = subTotal * 0.25m;
            }
            else
            {
                if (discount == "WELCOME5")
                {
                    if (customer.CreatedAt > DateTime.Now.AddMonths(-12))
                    {
                        discountAmount = subTotal * 0.05m;
                    }
                    else
                    {
                        discountAmount = 0;
                    }
                }
                else
                {
                    discountAmount = 0;
                }
            }
        }

        if (customer.LoyaltyLevel == "Gold")
        {
            if (discountAmount == 0)
            {
                discountAmount = subTotal * 0.03m;
            }
            else
            {
                if (discountAmount > subTotal * 0.25m)
                {
                    discountAmount = subTotal * 0.25m;
                }
            }
        }

        if (discountAmount < 0)
        {
            discountAmount = 0;
        }

        if (discountAmount > subTotal)
        {
            discountAmount = subTotal;
        }

        decimal taxableAmount = subTotal - discountAmount;
        decimal taxRate = 0.0825m;
        var state = "";
        try
        {
            state = request.ShippingAddress.Substring(request.ShippingAddress.Length - 2).ToUpper();
        }
        catch
        {
        }

        if (state == "OR")
        {
            taxRate = 0;
        }
        else
        {
            if (state == "CA")
            {
                taxRate = 0.095m;
            }
            else
            {
                if (state == "NY")
                {
                    taxRate = 0.08875m;
                }
                else
                {
                    taxRate = 0.0825m;
                }
            }
        }

        decimal tax = taxableAmount * taxRate;
        decimal taxAgain = (subTotal - discountAmount) * taxRate;
        if (taxAgain != tax)
        {
            tax = taxAgain;
        }

        decimal shipping = 7.99m;
        if (subTotal > 100)
        {
            shipping = 0;
        }
        else
        {
            if (request.Quantity > 5)
            {
                shipping = 12.99m;
            }
        }

        if (customer.LoyaltyLevel == "Gold")
        {
            if (shipping > 0)
            {
                shipping = shipping - 2;
            }
        }

        decimal grandTotal = taxableAmount + tax + shipping;
        if (grandTotal < 0)
        {
            grandTotal = 0;
        }

        if (request.Quantity > product.Stock)
        {
            http.Items["stock-warning"] = "Quantity is one above current stock";
        }

        product.Stock = product.Stock - request.Quantity;
        product.UpdatedAt = DateTime.Now;
        product.LastOrderedByCustomerId = customer.Id;

        var order = new Order
        {
            CustomerId = customer.Id,
            CustomerName = customer.Name,
            CustomerEmail = customer.Email,
            ProductId = product.Id,
            ProductName = productName,
            ProductSku = sku,
            Quantity = request.Quantity,
            UnitPrice = request.UnitPrice,
            SubTotal = subTotal,
            DiscountCode = discount,
            DiscountAmount = discountAmount,
            TaxRate = taxRate,
            TaxAmount = tax,
            ShippingAmount = shipping,
            Total = grandTotal,
            ShippingAddress = request.ShippingAddress,
            CreatedAt = DateTime.Now,
            Status = "Pending"
        };

        db.Orders.Add(order);
        try
        {
            db.SaveChanges();
        }
        catch
        {
        }

        var response = new
        {
            orderId = order.Id,
            customerId = customer.Id,
            customerName = customer.Name,
            productId = product.Id,
            productName = product.Name,
            sku = product.Sku,
            quantity = request.Quantity,
            unitPrice = request.UnitPrice,
            subTotal = subTotal,
            discountCode = discount,
            discountAmount = discountAmount,
            taxRate = taxRate,
            taxAmount = tax,
            shipping = shipping,
            total = grandTotal,
            stockRemaining = product.Stock,
            status = order.Status,
            createdAt = order.CreatedAt
        };

        await Task.CompletedTask;
        return Results.Created($"/api/orders/{order.Id}", response);
    }
}

public class OrderRequest
{
    public int CustomerId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string DiscountCode { get; set; }
    public string ShippingAddress { get; set; }
}

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
}

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public bool IsActive { get; set; }
    public string LoyaltyLevel { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Sku { get; set; }
    public int Stock { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? LastOrderedByCustomerId { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; }
    public string CustomerEmail { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string ProductSku { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }
    public string DiscountCode { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal ShippingAmount { get; set; }
    public decimal Total { get; set; }
    public string ShippingAddress { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; }
}
