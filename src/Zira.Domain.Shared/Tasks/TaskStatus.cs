using Ardalis.SmartEnum;

namespace Zira.Tasks;

public class TaskStatus : SmartEnum<TaskStatus>
{
    public static readonly TaskStatus Backlog = new(nameof(Backlog), 0);
    public static readonly TaskStatus Todo = new(nameof(Todo), 1);
    public static readonly TaskStatus InProgress = new(nameof(InProgress), 2);
    public static readonly TaskStatus InReview = new(nameof(InReview), 3);
    public static readonly TaskStatus Done = new(nameof(Done), 4);

    internal TaskStatus(string name, int value)
        : base(name, value) { }
}
