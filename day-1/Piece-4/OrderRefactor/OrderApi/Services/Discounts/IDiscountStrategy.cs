using OrderApi.Models;

namespace OrderApi.Services.Discounts;

public sealed record DiscountContext(
    Customer Customer,
    string DiscountCode,
    decimal SubTotal,
    DateTimeOffset Now);

/// <summary>
/// One independent discount rule. OrderService applies the first strategy whose
/// <see cref="IsApplicable"/> returns true, in dependency-injection registration order.
/// </summary>
public interface IDiscountStrategy
{
    bool IsApplicable(DiscountContext context);

    decimal Calculate(DiscountContext context);
}
