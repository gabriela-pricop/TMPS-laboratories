using Lab4.Domain.Orders;
using Lab4.Patterns.Composite;

namespace Lab4.Patterns.Command;

public class AddGiftBoxCommand : IOrderCommand
{
    private readonly BakeryOrder order;
    private readonly GiftBox box;

    public AddGiftBoxCommand(BakeryOrder order, GiftBox box)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(box);

        this.order = order;
        this.box = box;
    }

    public string Description => $"add gift box \"{box.Name}\" ({box.Items.Count} item(s))";

    public void Execute() => order.Add(box);

    public void Undo() => order.Remove(box);
}
