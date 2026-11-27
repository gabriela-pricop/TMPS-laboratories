using Lab4.Domain.Models;
using Lab4.Patterns.Composite;

namespace Lab4.Patterns.Strategy;

public class GiftBoxDiscountPricing : IPricingStrategy
{
    private readonly IPricingStrategy inner;
    private readonly int minimumItems;
    private readonly decimal discountRate;

    public GiftBoxDiscountPricing(IPricingStrategy inner)
        : this(inner, 3, 0.15m)
    {
    }

    public GiftBoxDiscountPricing(IPricingStrategy inner, int minimumItems, decimal discountRate)
    {
        ArgumentNullException.ThrowIfNull(inner);

        if (minimumItems < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(minimumItems));
        }

        if (discountRate is <= 0m or >= 1m)
        {
            throw new ArgumentOutOfRangeException(nameof(discountRate), "Use a rate between 0 and 1.");
        }

        this.inner = inner;
        this.minimumItems = minimumItems;
        this.discountRate = discountRate;
    }

    public string Name =>
        $"{inner.Name}, {discountRate * 100:0}% off boxes of {minimumItems}+";

    public decimal PriceOf(IBakedItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        decimal fullPrice = inner.PriceOf(item);

        if (item is GiftBox box && box.Items.Count >= minimumItems)
        {
            return decimal.Round(fullPrice * (1m - discountRate), 2);
        }

        return fullPrice;
    }
}