using System.ComponentModel.DataAnnotations;
using Volo.Abp.Content;

namespace Zira.Workspaces;

public class CreateUpdateWorkspaceDto
{
    [Required]
    [StringLength(60)]
    public string Name { get; set; } = string.Empty;
    public IRemoteStreamContent? Icon { get; set; }
}
