using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;

namespace Zira.Workspaces;

public class Workspace : FullAuditedAggregateRootWithUser<Guid, IdentityUser>
{
    protected Workspace() { }

    public Workspace(Guid id)
        : base(id) { }

    public Workspace(Guid id, string name)
        : base(id) => Name = name;

    public string Name { get; set; } = string.Empty;
    public Guid? IconId { get; set; }
    public virtual ICollection<IdentityUser> Users { get; set; } = [];

    public void ChangeName(string name, Guid userId)
    {
        AddLocalEvent(new WorkspaceNameChangedEvent(Id, name, userId));
    }
}
