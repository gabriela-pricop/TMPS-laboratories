namespace Lab4.Patterns.Command;

public class OrderInvoker
{
    private readonly Stack<IOrderCommand> done = new Stack<IOrderCommand>();
    private readonly List<string> log = new List<string>();

    public IReadOnlyList<string> Log => log;

    public bool CanUndo => done.Count > 0;

    public void Run(IOrderCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        command.Execute();
        done.Push(command);
        log.Add(command.Description);
    }

    public string? UndoLast()
    {
        if (done.Count == 0)
        {
            return null;
        }

        IOrderCommand command = done.Pop();
        command.Undo();
        log.Add($"undo {command.Description}");

        return command.Description;
    }
}
