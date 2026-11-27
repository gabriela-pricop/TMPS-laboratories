using Lab4.Domain.Models;

namespace Lab4.Patterns.Observer;

public class AllergenWarningObserver : IOrderObserver
{
    private readonly SortedSet<string> announced = new SortedSet<string>(StringComparer.Ordinal);

    public IReadOnlyCollection<string> Announced => announced;

    public void OnOrderEvent(OrderEvent orderEvent)
    {
        ArgumentNullException.ThrowIfNull(orderEvent);

        if (orderEvent.Kind != OrderEventKind.ItemAdded || orderEvent.Item == null)
        {
            return;
        }

        IEnumerable<string> allergens = orderEvent.Item.Ingredients
            .Select(ingredient => ingredient.Type)
            .Where(type => type.HasAllergen)
            .Select(type => type.Allergen)
            .Distinct()
            .OrderBy(allergen => allergen, StringComparer.Ordinal);

        foreach (string allergen in allergens)
        {
            if (announced.Add(allergen))
            {
                Console.WriteLine($"  [allergens] this order now contains {allergen}");
            }
        }
    }
}