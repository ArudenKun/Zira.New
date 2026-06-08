using System.Collections.Generic;
using Volo.Abp.AspNetCore.Mvc.UI.Bundling;
using Volo.Abp.Localization;

namespace Zira.Web.Bundling;

public class AdminLteThemeGlobalStyleContributor : BundleContributor
{
    public override void ConfigureBundle(BundleConfigurationContext context)
    {
        context.Files.AddIfNotContains(
            CultureHelper.IsRtl
                ? "/libs/admin-lte/adminlte.rtl.css"
                : "/libs/admin-lte/adminlte.css"
        );
        context.Files.AddIfNotContains("/libs/bootstrap-icons/font/bootstrap-icons.css");
        context.Files.AddIfNotContains("/libs/overlayscrollbars/overlayscrollbars.css");
    }
}
