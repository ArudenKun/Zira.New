using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Shared.Toolbars;
using Volo.Abp.Users;
using Zira.Web.Themes.AdminLte.Components.Toolbar.UserMenu;

namespace Zira.Web.Themes.AdminLte.Toolbars;

public class AdminLteThemeMainTopToolbarContributor : IToolbarContributor
{
    public Task ConfigureToolbarAsync(IToolbarConfigurationContext context)
    {
        if (context.Toolbar.Name is not StandardToolbars.Main || context.Theme is not AdminLteTheme)
        {
            return Task.CompletedTask;
        }

        // var languageProvider = context.ServiceProvider.GetRequiredService<ILanguageProvider>();
        //
        // //TODO: This duplicates GetLanguages() usage. Can we eliminate this?
        // var languages = await languageProvider.GetLanguagesAsync();
        // if (languages.Count > 1)
        // {
        //     context.Toolbar.Items.Add(new ToolbarItem(typeof(LanguageSwitchViewComponent)));
        // }

        if (context.ServiceProvider.GetRequiredService<ICurrentUser>().IsAuthenticated)
        {
            context.Toolbar.Items.Add(new ToolbarItem(typeof(UserMenuViewComponent)));
        }

        return Task.CompletedTask;
    }
}
