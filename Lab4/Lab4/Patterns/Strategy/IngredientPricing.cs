using Lab4.Domain.Models;

namespace Lab4.Patterns.Strategy;

public class IngredientPricing : IPricingStrategy
{
    private readonly decimal pricePerGram;
    private readonly decimal pricePerIngredient;

    public IngredientPricing()
        : this(0.12m, 1.50m)
    {
    }

    public IngredientPricing(decimal pricePerGram, decimal pricePerIngredient)
    {
        if (pricePerGram <= 0m || pricePerIngredient < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(pricePerGram), "Rates must be positive.");
        }

        this.pricePerGram = pricePerGram;
        this.pricePerIngredient = pricePerIngredient;
    }

    public string Name =>
        $"Per gram + per ingredient ({pricePerGram:0.00} lei/g + {pricePerIngredient:0.00} lei/ingredient)";

    public decimal PriceOf(IBakedItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        decimal weightPart = (decimal)item.TotalWeightInGrams * pricePerGram;
        decimal workPart = item.Ingredients.Count * pricePerIngredient;

        return decimal.Round(weightPart + workPart, 2);
    }
}