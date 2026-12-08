namespace OrderApi.Services.Discounts;

public sealed class VipDiscountStrategy : IDiscountStrategy
{
    private const decimal Rate = 0.25m;

    public bool IsApplicable(DiscountContext context) =>
        context.DiscountCode == "VIP25" && context.Customer.LoyaltyLevel == "Gold";

    public decimal Calculate(DiscountContext context) => context.SubTotal * Rate;
}
