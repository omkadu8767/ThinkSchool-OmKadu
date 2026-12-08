using OrderApi.Models;
using OrderApi.Services.Discounts;
using Xunit;

namespace OrderApi.Tests;

public sealed class DiscountStrategyTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData("SAVE10", "Standard", 24, 10)]
    [InlineData("VIP25", "Gold", 24, 25)]
    [InlineData("VIP25", "Standard", 24, 0)]
    [InlineData("WELCOME5", "Standard", 6, 5)]
    [InlineData("WELCOME5", "Standard", 13, 0)]
    [InlineData("WELCOME5", "Gold", 13, 3)]
    [InlineData("UNKNOWN", "Gold", 24, 3)]
    [InlineData("", "Gold", 24, 3)]
    [InlineData("", "Standard", 24, 0)]
    [InlineData("SAVE10", "Gold", 24, 10)]
    public void StrategyChain_ProducesExpectedDiscountPercentage(
        string code, string loyalty, int accountAgeMonths, decimal expectedPercent)
    {
        var context = Context(code, loyalty, accountAgeMonths);

        var amount = ApplyChain(AllStrategies(), context);

        Assert.Equal(context.SubTotal * expectedPercent / 100m, amount);
    }

    [Fact]
    public void NewStrategy_CanBeAddedWithoutChangingExistingOnes()
    {
        var strategies = AllStrategies().Prepend(new FlatTwentyStrategy()).ToArray();

        var amount = ApplyChain(strategies, Context("FLAT20", "Standard", 24));

        Assert.Equal(20m, amount);
    }

    private static DiscountContext Context(string code, string loyalty, int accountAgeMonths) =>
        new(
            new Customer
            {
                Id = 1,
                Name = "Alex",
                Email = "alex@example.test",
                IsActive = true,
                LoyaltyLevel = loyalty,
                CreatedAt = Now.AddMonths(-accountAgeMonths)
            },
            code,
            200m,
            Now);

    private static IDiscountStrategy[] AllStrategies() =>
    [
        new SaveTenDiscountStrategy(),
        new VipDiscountStrategy(),
        new WelcomeDiscountStrategy(),
        new GoldMemberDiscountStrategy()
    ];

    // Mirrors OrderService's selection rule: first applicable strategy wins.
    private static decimal ApplyChain(IEnumerable<IDiscountStrategy> strategies, DiscountContext context) =>
        strategies.FirstOrDefault(s => s.IsApplicable(context))?.Calculate(context) ?? 0m;

    private sealed class FlatTwentyStrategy : IDiscountStrategy
    {
        public bool IsApplicable(DiscountContext context) => context.DiscountCode == "FLAT20";

        public decimal Calculate(DiscountContext context) => 20m;
    }
}
