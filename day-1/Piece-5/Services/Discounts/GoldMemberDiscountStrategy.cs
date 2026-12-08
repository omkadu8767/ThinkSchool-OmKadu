namespace OrderApi.Services.Discounts;

/// <summary>
/// Automatic Gold-member discount. It ignores the discount code, so it must be registered
/// last: it only takes effect when no code-based strategy applied.
/// </summary>
public sealed class GoldMemberDiscountStrategy : IDiscountStrategy
{
    private const decimal Rate = 0.03m;

    public bool IsApplicable(DiscountContext context) => context.Customer.LoyaltyLevel == "Gold";

    public decimal Calculate(DiscountContext context) => context.SubTotal * Rate;
}
