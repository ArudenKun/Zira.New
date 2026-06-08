using Volo.Abp.AspNetCore.Mvc.UI.Theming;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.AspNetCore.Mvc.UI.Theme.AdminLte;

[ThemeName(Name)]
public class AdminLteTheme : ITheme, ITransientDependency
{
    public const string Name = "AdminLte";

    public virtual string GetLayout(string name, bool fallbackToDefault = true) =>
        name switch
        {
            StandardLayouts.Application => "~/Themes/AdminLte/Layouts/Application.cshtml",
            StandardLayouts.Account => "~/Themes/AdminLte/Layouts/Account.cshtml",
            StandardLayouts.Empty => "~/Themes/AdminLte/Layouts/Empty.cshtml",
            _ => fallbackToDefault ? "~/Themes/AdminLte/Layouts/Application.cshtml" : string.Empty,
        };
}
