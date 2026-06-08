using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;
using Zira.Projects;
using Zira.Tasks.Events;
using Zira.Workspaces;

namespace Zira.Tasks;

public class Task : FullAuditedAggregateRootWithUser<Guid, IdentityUser>, IHasWorkspace
{
    protected Task() { }

    public Task(Guid id)
        : base(id) { }

    public Task(Guid id, Guid workspaceId, Guid assigneeId, Guid projectId, string name)
        : base(id)
    {
        Name = name;
        WorkspaceId = workspaceId;
        AssigneeId = assigneeId;
        ProjectId = projectId;
    }

    public Task(
        Guid id,
        Guid workspaceId,
        Guid assigneeId,
        Guid projectId,
        string name,
        string description
    )
        : this(id, workspaceId, assigneeId, projectId, name)
    {
        Description = description;
    }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatus Status { get; set; } = TaskStatus.Backlog;
    public Guid? WorkspaceId { get; set; }
    public virtual Workspace Workspace { get; set; } = null!;
    public Guid AssigneeId { get; set; }
    public virtual IdentityUser Assignee { get; set; } = null!;
    public Guid ProjectId { get; set; }
    public virtual Project Project { get; set; } = null!;
    public int Position { get; set; }
    public DateTime? DueDate { get; set; }

    public void ChangeStatus(TaskStatus status)
    {
        Status = status;
        AddLocalEvent(
            new TaskStatusChangedEvent(Id, WorkspaceId, AssigneeId, ProjectId, Status, DueDate)
        );
    }
}
