using System;

namespace Zira.Workspaces;

public interface IHasWorkspace
{
    Guid? WorkspaceId { get; set; }
}
