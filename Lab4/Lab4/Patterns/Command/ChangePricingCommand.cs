using Lab4.Domain.Orders;
using Lab4.Patterns.Strategy;

namespace Lab4.Patterns.Command;

public class ChangePricingCommand : IOrderCommand
{
    private readonly BakeryOrder order;
    private readonly IPricingStrategy pricing;
    private IPricingStrategy? previous;

    public ChangePricingCommand(BakeryOrder order, IPricingStrategy pricing)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(pricing);

        this.order = order;
        this.pricing = pricing;
    }

    public string Description => $"switch pricing to {pricing.Name}";

    public void Execute() => previous = order.UsePricing(pricing);

    public void Undo()
    {
        if (previous != null)
        {
            order.UsePricing(previous);
            previous = null;
        }
    }
}
