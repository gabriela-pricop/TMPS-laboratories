using Lab4.Patterns.Observer;

namespace Lab3.Patterns.Observer;

public class ReceiptPrinter : IOrderObserver
{
    public void OnOrderEvent(OrderEvent orderEvent)
    {
        ArgumentNullException.ThrowIfNull(orderEvent);

        switch (orderEvent.Kind)
        {
            case OrderEventKind.ItemAdded:
                Console.WriteLine(
                    $"  [receipt] + {orderEvent.Message} -> order total {orderEvent.OrderTotal:0.00} lei");
                break;

            case OrderEventKind.ItemRemoved:
                Console.WriteLine(
                    $"  [receipt] - {orderEvent.Message} -> order total {orderEvent.OrderTotal:0.00} lei");
                break;

            case OrderEventKind.PricingChanged:
                Console.WriteLine(
                    $"  [receipt] priced again with {orderEvent.Message} -> {orderEvent.OrderTotal:0.00} lei");
                break;

            case OrderEventKind.CheckedOut:
                Console.WriteLine(
                    $"  [receipt] order closed at {orderEvent.OrderTotal:0.00} lei");
                break;
        }
    }
}