using Lab4.Domain.Models;
using Lab4.Domain.Shops;
using Lab4.Patterns.Composite;
using Lab4.Patterns.Flyweight;
using Lab4.Patterns.Strategy;
using TestLab4.TestDoubles;

namespace TestLab4;

[TestFixture]
public class StrategyTests
{
    private IngredientTypeFactory types = null!;

    [SetUp]
    public void SetUp()
    {
        types = new IngredientTypeFactory();
    }

    [Test]
    public void PerGramPricing_ChargesOnlyForWeight()
    {
        IPricingStrategy pricing = new PerGramPricing(0.20m);

        Assert.Multiple(() =>
        {
            Assert.That(pricing.PriceOf(new StubBakedItem("A", 100, 0)), Is.EqualTo(20.00m));
            Assert.That(pricing.PriceOf(new StubBakedItem("B", 250, 0)), Is.EqualTo(50.00m));
        });
    }

    [Test]
    public void IngredientPricing_AddsAFeeForEveryIngredientEntry()
    {
        IngredientType flour = types.Get("All-purpose flour");

        StubBakedItem plain = new StubBakedItem("A", 100, 0, new Ingredient(flour, 100));
        StubBakedItem complex = new StubBakedItem(
            "B", 100, 0, new Ingredient(flour, 50), new Ingredient(flour, 50));

        IPricingStrategy pricing = new IngredientPricing(0.10m, 1.50m);

        Assert.Multiple(() =>
        {
            Assert.That(pricing.PriceOf(plain), Is.EqualTo(11.50m));
            Assert.That(pricing.PriceOf(complex), Is.EqualTo(13.00m));
        });
    }

    [Test]
    public void GiftBoxDiscountPricing_DiscountsAFullBoxOnly()
    {
        IPricingStrategy inner = new PerGramPricing(0.20m);
        IPricingStrategy discounted = new GiftBoxDiscountPricing(inner, 3, 0.15m);

        GiftBox smallBox = new GiftBox("Small")
            .Add(new StubBakedItem("A", 100, 0))
            .Add(new StubBakedItem("B", 100, 0));

        GiftBox fullBox = new GiftBox("Full")
            .Add(new StubBakedItem("A", 100, 0))
            .Add(new StubBakedItem("B", 100, 0))
            .Add(new StubBakedItem("C", 100, 0));

        Assert.Multiple(() =>
        {
            Assert.That(discounted.PriceOf(smallBox), Is.EqualTo(40.00m));
            Assert.That(discounted.PriceOf(fullBox), Is.EqualTo(51.00m));
        });
    }

    [Test]
    public void GiftBoxDiscountPricing_LeavesASingleProductAtFullPrice()
    {
        IPricingStrategy inner = new PerGramPricing(0.20m);
        IPricingStrategy discounted = new GiftBoxDiscountPricing(inner, 3, 0.15m);

        IBakedItem cookie = new CookieShop(types).Order(1);

        Assert.That(discounted.PriceOf(cookie), Is.EqualTo(inner.PriceOf(cookie)));
    }

    [Test]
    public void EveryStrategy_PricesARealRecipeWithoutChangingIt()
    {
        IBakedItem cookie = new CookieShop(types).Order(1);
        double weightBefore = cookie.TotalWeightInGrams;

        List<IPricingStrategy> strategies = new List<IPricingStrategy>
        {
            new PerGramPricing(),
            new IngredientPricing(),
            new GiftBoxDiscountPricing(new PerGramPricing()),
            new GiftBoxDiscountPricing(new IngredientPricing())
        };

        foreach (IPricingStrategy pricing in strategies)
        {
            Assert.Multiple(() =>
            {
                Assert.That(pricing.Name, Is.Not.Empty);
                Assert.That(pricing.PriceOf(cookie), Is.GreaterThan(0m));
                Assert.That(cookie.TotalWeightInGrams, Is.EqualTo(weightBefore));
            });
        }
    }

    [Test]
    public void Pricing_RejectsRatesThatMakeNoSense()
    {
        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new PerGramPricing(0m));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new GiftBoxDiscountPricing(new PerGramPricing(), 3, 1m));
            Assert.Throws<ArgumentNullException>(() => new GiftBoxDiscountPricing(null!));
        });
    }
}
