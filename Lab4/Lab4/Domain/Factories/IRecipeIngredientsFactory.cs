using Lab4.Domain.Models;

namespace Lab4.Domain.Factories;

public interface IRecipeIngredientsFactory
{
    IReadOnlyList<Ingredient> CreateDryIngredients();

    IReadOnlyList<Ingredient> CreateFatsAndSugars();

    IReadOnlyList<Ingredient> CreateWetIngredients();

    IReadOnlyList<Ingredient> CreateFlavourAdditions();
}