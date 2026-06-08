using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace Zira.Web.Themes.AdminLte.Components.Brand;

public class BrandViewComponent : AbpViewComponent
{
    public virtual IViewComponentResult Invoke()
    {
        return View("~/Themes/AdminLte/Components/Brand/Default.cshtml");
    }
}
