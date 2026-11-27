using Lab4.Domain.Models;

namespace Lab4.Patterns.Strategy;

public class PerGramPricing : IPricingStrategy
{
    private readonly decimal pricePerGram;

    public PerGramPricing()
        : this(0.18m)
    {
    }

    public PerGramPricing(decimal pricePerGram)
    {
        if (pricePerGram <= 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pricePerGram), "A gram cannot be free or cost less than nothing.");
        }

        this.pricePerGram = pricePerGram;
    }

    public string Name => $"Per gram ({pricePerGram:0.00} lei/g)";

    public decimal PriceOf(IBakedItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return decimal.Round((decimal)item.TotalWeightInGrams * pricePerGram, 2);
    }
}