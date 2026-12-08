namespace OrderApi.Services.Discounts;

public sealed class WelcomeDiscountStrategy : IDiscountStrategy
{
    private const decimal Rate = 0.05m;

    public bool IsApplicable(DiscountContext context) =>
        context.DiscountCode == "WELCOME5" &&
        context.Customer.CreatedAt > context.Now.AddMonths(-12);

    public decimal Calculate(DiscountContext context) => context.SubTotal * Rate;
}
