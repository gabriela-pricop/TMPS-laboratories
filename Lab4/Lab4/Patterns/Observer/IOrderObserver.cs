using Lab4.Patterns.Observer;

namespace Lab4.Patterns.Observer;

public interface IOrderObserver
{
    void OnOrderEvent(OrderEvent orderEvent);
}