using System;
using Volo.Abp.Application.Dtos;

namespace Zira.Workspaces;

public class WorkspaceDto : EntityDto<Guid>
{
    public string Name { get; set; } = string.Empty;
    public Guid? IconId { get; set; }
    public string InviteCode { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
}
