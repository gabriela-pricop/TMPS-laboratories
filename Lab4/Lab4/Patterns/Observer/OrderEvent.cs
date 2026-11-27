using Lab4.Domain.Models;

namespace Lab4.Patterns.Observer;

public class OrderEvent
{
    public OrderEvent(OrderEventKind kind, string message, IBakedItem? item, decimal orderTotal)
    {
        Kind = kind;
        Message = message;
        Item = item;
        OrderTotal = orderTotal;
    }

    public OrderEventKind Kind { get; }

    public string Message { get; }

    public IBakedItem? Item { get; }

    public decimal OrderTotal { get; }
}