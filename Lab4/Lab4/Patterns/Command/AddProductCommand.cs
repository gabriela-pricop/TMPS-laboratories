using Lab4.Domain.Models;
using Lab4.Domain.Orders;

namespace Lab4.Patterns.Command;

public class AddProductCommand : IOrderCommand
{
    private readonly BakeryOrder order;
    private readonly IBakedItem item;

    public AddProductCommand(BakeryOrder order, IBakedItem item)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(item);

        this.order = order;
        this.item = item;
    }

    public string Description => $"add {item.Name}";

    public void Execute() => order.Add(item);

    public void Undo() => order.Remove(item);
}
