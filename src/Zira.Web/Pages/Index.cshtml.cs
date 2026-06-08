using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Users;
using Zira.Web.Common;
using Zira.Workspaces;

namespace Zira.Web.Pages;

public class IndexModel : ZiraPageModel
{
    protected IWorkspaceAppService WorkspaceAppService =>
        LazyServiceProvider.LazyGetRequiredService<IWorkspaceAppService>();

    [BindProperty]
    public IReadOnlyList<WorkspaceDto> Workspaces { get; set; } = [];

    public virtual async Task OnGetAsync()
    {
        Workspaces = await WorkspaceAppService.GetListByUserIdAsync(CurrentUser.GetId());
    }
}
