using OrderApi.DTOs;
using OrderApi.Models;
using OrderApi.Repositories;

namespace OrderApi.Services;

public sealed class OrderService(IOrderRepository repository) : IOrderService
{
    private const int MaximumOrderQuantity = 500;
    private const int RestrictedCustomerId = 3;
    private const decimal MaximumUnitPrice = 100_000m;
    private const decimal MinimumPriceMultiplier = 0.5m;
    private const decimal MaximumPriceMultiplier = 2m;
    private const decimal SaveTenDiscount = 0.10m;
    private const decimal VipDiscount = 0.25m;
    private const decimal WelcomeDiscount = 0.05m;
    private const decimal GoldMemberDiscount = 0.03m;
    private const decimal MaximumDiscount = 0.25m;
    private const decimal DefaultTaxRate = 0.0825m;
    private const decimal StandardShippingFee = 7.99m;
    private const decimal LargeOrderShippingFee = 12.99m;
    private const decimal GoldShippingDiscount = 2m;
    private const decimal FreeShippingThreshold = 100m;

    private static readonly IReadOnlyDictionary<string, decimal> TaxRates =
        new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            ["OR"] = 0m,
            ["CA"] = 0.095m,
            ["NY"] = 0.08875m
        };

    public async Task<OrderServiceResult> CreateAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = Validate(request);
        if (validationError is not null)
        {
            return OrderServiceResult.Fail(OrderFailure.InvalidRequest, validationError);
        }

        var customer = await repository.GetCustomerAsync(request.CustomerId, cancellationToken);
        if (customer is null)
        {
            return OrderServiceResult.Fail(OrderFailure.CustomerNotFound, "Customer could not be found.");
        }

        if (customer.Id == RestrictedCustomerId || !customer.IsActive)
        {
            return OrderServiceResult.Fail(OrderFailure.CustomerInactive, "Customer account is not allowed to order.");
        }

        var product = await repository.GetProductAsync(request.ProductId, cancellationToken);
        if (product is null)
        {
            return OrderServiceResult.Fail(OrderFailure.ProductNotFound, "Product could not be found.");
        }

        if (!product.IsActive)
        {
            return OrderServiceResult.Fail(OrderFailure.ProductInactive, "Product is not available for sale.");
        }

        if (request.Quantity > product.Stock)
        {
            return OrderServiceResult.Fail(
                OrderFailure.InsufficientStock,
                $"There is not enough stock. Available quantity: {product.Stock}.");
        }

        if (request.UnitPrice > product.Price * MaximumPriceMultiplier ||
            request.UnitPrice < product.Price * MinimumPriceMultiplier)
        {
            return OrderServiceResult.Fail(
                OrderFailure.InvalidPrice,
                "Submitted price is not acceptable.");
        }

        var now = DateTimeOffset.UtcNow;
        var discountCode = (request.DiscountCode ?? string.Empty).Trim().ToUpperInvariant();
        var subTotal = request.UnitPrice * request.Quantity;
        var discountAmount = CalculateDiscount(customer, discountCode, subTotal, now);
        var taxableAmount = subTotal - discountAmount;
        var taxRate = GetTaxRate(request.ShippingAddress);
        var taxAmount = taxableAmount * taxRate;
        var shippingAmount = CalculateShipping(subTotal, request.Quantity, customer.LoyaltyLevel);
        var total = taxableAmount + taxAmount + shippingAmount;

        product.Stock -= request.Quantity;
        product.UpdatedAt = now;
        product.LastOrderedByCustomerId = customer.Id;
        product.Version++;

        var order = new Order
        {
            CustomerId = customer.Id,
            CustomerName = customer.Name,
            CustomerEmail = customer.Email,
            ProductId = product.Id,
            ProductName = product.Name,
            ProductSku = product.Sku,
            Quantity = request.Quantity,
            UnitPrice = request.UnitPrice,
            SubTotal = subTotal,
            DiscountCode = discountCode,
            DiscountAmount = discountAmount,
            TaxRate = taxRate,
            TaxAmount = taxAmount,
            ShippingAmount = shippingAmount,
            Total = total,
            ShippingAddress = request.ShippingAddress.Trim(),
            CreatedAt = now,
            Status = "Pending"
        };

        if (!await repository.SaveOrderAsync(order, cancellationToken))
        {
            return OrderServiceResult.Fail(
                OrderFailure.InsufficientStock,
                "Inventory changed while placing the order. Please try again.");
        }

        return OrderServiceResult.Success(new OrderResponse(
            order.Id,
            customer.Id,
            customer.Name,
            product.Id,
            product.Name,
            product.Sku,
            request.Quantity,
            request.UnitPrice,
            subTotal,
            discountCode,
            discountAmount,
            taxRate,
            taxAmount,
            shippingAmount,
            total,
            product.Stock,
            order.Status,
            order.CreatedAt));
    }

    private static string? Validate(CreateOrderRequest request)
    {
        if (request.CustomerId < 1 || request.ProductId < 1)
        {
            return "Customer id and product id must be greater than zero.";
        }

        if (request.Quantity is < 1 or > MaximumOrderQuantity)
        {
            return $"Quantity must be between 1 and {MaximumOrderQuantity}.";
        }

        if (request.UnitPrice <= 0 || request.UnitPrice > MaximumUnitPrice)
        {
            return $"Unit price must be greater than zero and no more than {MaximumUnitPrice}.";
        }

        if (string.IsNullOrWhiteSpace(request.ShippingAddress) ||
            request.ShippingAddress.Trim().Length is < 8 or > 250)
        {
            return "Shipping address must be between 8 and 250 characters.";
        }

        return null;
    }

    private static decimal CalculateDiscount(
        Customer customer,
        string discountCode,
        decimal subTotal,
        DateTimeOffset now)
    {
        var discountRate = discountCode switch
        {
            "SAVE10" => SaveTenDiscount,
            "VIP25" when customer.LoyaltyLevel == "Gold" => VipDiscount,
            "WELCOME5" when customer.CreatedAt > now.AddMonths(-12) => WelcomeDiscount,
            _ => 0m
        };

        var discountAmount = subTotal * discountRate;
        if (customer.LoyaltyLevel == "Gold")
        {
            discountAmount = discountAmount == 0
                ? subTotal * GoldMemberDiscount
                : Math.Min(discountAmount, subTotal * MaximumDiscount);
        }

        return Math.Clamp(discountAmount, 0m, subTotal);
    }

    private static decimal GetTaxRate(string shippingAddress)
    {
        var address = shippingAddress.TrimEnd();
        var state = address.Length >= 2 ? address[^2..] : string.Empty;
        return TaxRates.TryGetValue(state, out var taxRate) ? taxRate : DefaultTaxRate;
    }

    private static decimal CalculateShipping(decimal subTotal, int quantity, string loyaltyLevel)
    {
        if (subTotal > FreeShippingThreshold)
        {
            return 0m;
        }

        var shippingAmount = quantity > 5 ? LargeOrderShippingFee : StandardShippingFee;
        return loyaltyLevel == "Gold"
            ? shippingAmount - GoldShippingDiscount
            : shippingAmount;
    }
}
