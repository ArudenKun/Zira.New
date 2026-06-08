using Microsoft.AspNetCore.Authorization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;
using Zira.Localization;

namespace Zira.Web.Pages;

[Authorize]
public abstract class ZiraPageModel : AbpPageModel
{
    protected ZiraPageModel()
    {
        LocalizationResourceType = typeof(ZiraResource);
    }
}
