namespace Lab4.Patterns.Observer;

public interface IOrderPublisher
{
    void Attach(IOrderObserver observer);

    bool Detach(IOrderObserver observer);
}