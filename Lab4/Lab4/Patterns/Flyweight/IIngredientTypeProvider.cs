namespace Lab4.Patterns.Flyweight;

public interface IIngredientTypeProvider
{
    IngredientType Get(string name);
}