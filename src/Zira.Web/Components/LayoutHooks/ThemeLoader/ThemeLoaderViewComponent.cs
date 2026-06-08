using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace Zira.Web.Components.LayoutHooks.ThemeLoader;

public class ThemeLoaderViewComponent : AbpViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View("/Components/LayoutHooks/ThemeLoader/Default.cshtml");
    }
}
