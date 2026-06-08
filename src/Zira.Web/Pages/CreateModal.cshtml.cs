using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Zira.Web.Common;
using Zira.Workspaces;

namespace Zira.Web.Pages;

public class CreateWorkspaceModalModel : ZiraPageModel
{
    protected IWorkspaceAppService WorkspaceAppService =>
        LazyServiceProvider.LazyGetRequiredService<IWorkspaceAppService>();

    [BindProperty]
    public CreateWorkspaceInput Workspace { get; set; } = new();

    public void OnGet()
    {
        Workspace = new();
    }

    public async Task OnPostAsync()
    {
        var workspaces = await WorkspaceAppService.GetListAsync();
        if (workspaces.Any(x => x.Name.Equals(Workspace.Name)))
        {
            throw new UserFriendlyException(
                $"Workspace with the name {Workspace.Name} already exists"
            );
        }

        var dto = new CreateUpdateWorkspaceDto { Name = Workspace.Name };
        if (Workspace.Icon is { } iconFile)
        {
            dto.Icon = iconFile.ToRemoteStreamContent();
        }
        await WorkspaceAppService.CreateAsync(dto);
    }

    public class CreateWorkspaceInput
    {
        [Required]
        [StringLength(60)]
        public string Name { get; set; } = string.Empty;

        public IFormFile? Icon { get; set; }
    }
}
