using System;

namespace Zira.Workspaces;

public record WorkspaceNameChangedEvent(Guid Id, string Name, Guid UserId);
