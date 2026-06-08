using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace Zira.Web.Themes.AdminLte.Components.Header;

public class HeaderViewComponent : AbpViewComponent
{
    public virtual IViewComponentResult Invoke()
    {
        return View("~/Themes/AdminLte/Components/Header/Default.cshtml");
    }
}
