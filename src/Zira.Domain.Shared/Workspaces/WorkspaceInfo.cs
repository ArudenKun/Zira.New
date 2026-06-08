using System;

namespace Zira.Workspaces;

public class WorkspaceInfo
{
    /// <summary>
    /// Null indicates the host.
    /// Not null value for a workspace.
    /// </summary>
    public Guid? Id { get; }

    /// <summary>
    /// Name of the workspace if <see cref="Id"/> is not null.
    /// </summary>
    public string? Name { get; }

    public WorkspaceInfo(Guid? id, string? name = null)
    {
        Id = id;
        Name = name;
    }
}
