using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;
using Zira.Workspaces;

namespace Zira.Projects;

public class Project : FullAuditedAggregateRootWithUser<Guid, IdentityUser>, IHasWorkspace
{
    protected Project() { }

    public Project(Guid id)
        : base(id) { }

    public Project(Guid id, string name)
        : base(id)
    {
        Name = name;
    }

    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public Guid? WorkspaceId { get; set; }
    public virtual Workspace Workspace { get; set; } = null!;
}
