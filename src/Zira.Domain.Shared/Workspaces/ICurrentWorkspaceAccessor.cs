namespace Zira.Workspaces;

public interface ICurrentWorkspaceAccessor
{
    WorkspaceInfo? Current { get; set; }
}
