using System.Collections.Generic;
using Volo.Abp.AspNetCore.Mvc.UI.Bundling;

namespace Zira.Web.Bundling;

public class AdminLteThemeGlobalScriptContributor : BundleContributor
{
    public override void ConfigureBundle(BundleConfigurationContext context)
    {
        context.Files.AddIfNotContains("/libs/admin-lte/adminlte.js");
        context.Files.AddIfNotContains("/libs/overlayscrollbars/overlayscrollbars.browser.es6.js");
    }
}
