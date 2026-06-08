using System;
using Zira.Projects;
using Zira.Workspaces;

namespace Zira.Tasks.Events;

public record TaskStatusChangedEvent(
    Guid Id,
    Guid? WorkspaceId,
    Guid AssigneeId,
    Guid ProjectId,
    TaskStatus Status,
    DateTime? DueDate
);
