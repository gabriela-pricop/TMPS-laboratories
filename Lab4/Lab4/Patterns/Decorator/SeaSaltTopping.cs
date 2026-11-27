using Lab4.Domain.Models;
using Lab4.Patterns.Flyweight;

namespace Lab4.Patterns.Decorator;

public class SeaSaltTopping : BakedItemDecorator
{
    private readonly Ingredient topping;

    public SeaSaltTopping(IBakedItem inner, IIngredientTypeProvider types)
        : base(inner)
    {
        topping = new Ingredient(types.Get("Salt"), 4, "flaky, sprinkled on top");
    }

    public override string Name => $"{Inner.Name} + sea salt";

    public override IReadOnlyList<Ingredient> Ingredients =>
        Inner.Ingredients.Append(topping).ToList();

    public override double TotalWeightInGrams =>
        Inner.TotalWeightInGrams + topping.WeightInGrams;

    public override double TotalCalories => Inner.TotalCalories + topping.Calories;

    public override string Describe(int indentLevel) =>
        Inner.Describe(indentLevel)
        + $"{Indent.Of(indentLevel + 1)}+ {topping}{Environment.NewLine}";
}