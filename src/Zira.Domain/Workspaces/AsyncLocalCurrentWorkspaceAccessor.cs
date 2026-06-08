using System.Threading;

namespace Zira.Workspaces;

public class AsyncLocalCurrentWorkspaceAccessor : ICurrentWorkspaceAccessor
{
    public static AsyncLocalCurrentWorkspaceAccessor Instance { get; } = new();

    public WorkspaceInfo? Current
    {
        get => _currentScope.Value;
        set => _currentScope.Value = value;
    }

    private readonly AsyncLocal<WorkspaceInfo?> _currentScope;

    private AsyncLocalCurrentWorkspaceAccessor() =>
        _currentScope = new AsyncLocal<WorkspaceInfo?>();
}
