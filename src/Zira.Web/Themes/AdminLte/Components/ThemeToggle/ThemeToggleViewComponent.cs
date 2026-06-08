using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace Zira.Web.Themes.AdminLte.Components.ThemeToggle;

public class ThemeToggleViewComponent : AbpViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View("~/Themes/AdminLte/Components/ThemeToggle/Default.cshtml");
    }
}
