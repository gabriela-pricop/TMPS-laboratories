namespace Lab4.Patterns.Command;

public interface IOrderCommand
{
    string Description { get; }

    void Execute();

    void Undo();
}
