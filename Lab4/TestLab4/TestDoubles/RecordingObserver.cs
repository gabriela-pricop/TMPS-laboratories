using Lab4.Patterns.Observer;

namespace TestLab4.TestDoubles;

internal sealed class RecordingObserver : IOrderObserver
{
    private readonly List<OrderEvent> events = new List<OrderEvent>();

    public IReadOnlyList<OrderEvent> Events => events;

    public IReadOnlyList<OrderEventKind> Kinds => events.Select(e => e.Kind).ToList();

    public void OnOrderEvent(OrderEvent orderEvent) => events.Add(orderEvent);
}
