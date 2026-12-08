namespace OrderApi.Services.Discounts;

public sealed class SaveTenDiscountStrategy : IDiscountStrategy
{
    private const decimal Rate = 0.10m;

    public bool IsApplicable(DiscountContext context) => context.DiscountCode == "SAVE10";

    public decimal Calculate(DiscountContext context) => context.SubTotal * Rate;
}
