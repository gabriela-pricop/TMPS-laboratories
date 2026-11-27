using System.Text;
using Lab4.Domain.Models;

namespace Lab4.Patterns.Observer;

// Concrete observer: keeps the grams taken out of the store room.
public class StockLogger : IOrderObserver
{
    private readonly Dictionary<string, double> usedGrams =
        new Dictionary<string, double>(StringComparer.Ordinal);

    public IReadOnlyDictionary<string, double> UsedGrams => usedGrams;

    public void OnOrderEvent(OrderEvent orderEvent)
    {
        ArgumentNullException.ThrowIfNull(orderEvent);

        if (orderEvent.Item == null)
        {
            return;
        }

        int sign = orderEvent.Kind switch
        {
            OrderEventKind.ItemAdded => 1,
            OrderEventKind.ItemRemoved => -1,
            _ => 0
        };

        if (sign == 0)
        {
            return;
        }

        foreach (Ingredient ingredient in orderEvent.Item.Ingredients)
        {
            string name = ingredient.Type.Name;
            usedGrams.TryGetValue(name, out double current);
            double updated = current + sign * ingredient.WeightInGrams;

            if (updated <= 0.0)
            {
                usedGrams.Remove(name);
            }
            else
            {
                usedGrams[name] = updated;
            }
        }
    }

    public string Report()
    {
        if (usedGrams.Count == 0)
        {
            return "Nothing taken from stock yet." + Environment.NewLine;
        }

        StringBuilder text = new StringBuilder();

        foreach (KeyValuePair<string, double> entry in usedGrams.OrderByDescending(e => e.Value))
        {
            text.AppendLine($"  {entry.Key,-22} {entry.Value,8:0.0} g");
        }

        return text.ToString();
    }
}
