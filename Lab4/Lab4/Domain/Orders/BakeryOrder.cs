using Lab4.Domain.Models;
using Lab4.Patterns.Composite;
using Lab4.Patterns.Observer;
using Lab4.Patterns.Strategy;

namespace Lab4.Domain.Orders;

public class BakeryOrder : IOrderPublisher
{
    private readonly List<IOrderObserver> observers = new List<IOrderObserver>();
    private readonly GiftBox contents;

    public BakeryOrder(IPricingStrategy pricing)
        : this(pricing, "My order")
    {
    }

    public BakeryOrder(IPricingStrategy pricing, string name)
    {
        ArgumentNullException.ThrowIfNull(pricing);

        Pricing = pricing;
        contents = new GiftBox(name);
    }

    public IPricingStrategy Pricing { get; private set; }

    public GiftBox Contents => contents;

    public IReadOnlyList<IBakedItem> Items => contents.Items;

    public bool IsEmpty => contents.Items.Count == 0;

    public double TotalWeightInGrams => contents.TotalWeightInGrams;

    public double TotalCalories => contents.TotalCalories;

    public decimal Total =>
        Items.Aggregate(0m, (sum, item) => sum + Pricing.PriceOf(item));

    public void Attach(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);

        if (!observers.Contains(observer))
        {
            observers.Add(observer);
        }
    }

    public bool Detach(IOrderObserver observer) => observers.Remove(observer);

    public void Add(IBakedItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        contents.Add(item);
        Publish(new OrderEvent(OrderEventKind.ItemAdded, item.Name, item, Total));
    }

    public bool Remove(IBakedItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (!contents.Remove(item))
        {
            return false;
        }

        Publish(new OrderEvent(OrderEventKind.ItemRemoved, item.Name, item, Total));
        return true;
    }

    public IPricingStrategy UsePricing(IPricingStrategy pricing)
    {
        ArgumentNullException.ThrowIfNull(pricing);

        IPricingStrategy previous = Pricing;
        Pricing = pricing;

        Publish(new OrderEvent(OrderEventKind.PricingChanged, pricing.Name, null, Total));

        return previous;
    }

    public void Checkout() =>
        Publish(new OrderEvent(OrderEventKind.CheckedOut, contents.Name, contents, Total));

    public string Describe() => contents.Describe(0);

    private void Publish(OrderEvent orderEvent)
    {
        foreach (IOrderObserver observer in observers.ToList())
        {
            observer.OnOrderEvent(orderEvent);
        }
    }
}
