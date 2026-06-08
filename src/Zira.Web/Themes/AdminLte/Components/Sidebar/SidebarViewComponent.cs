using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.UI.Navigation;

namespace Zira.Web.Themes.AdminLte.Components.Sidebar;

public class SidebarViewComponent : AbpViewComponent
{
    public SidebarViewComponent(IMenuManager menuManager)
    {
        MenuManager = menuManager;
    }

    protected IMenuManager MenuManager { get; }

    public virtual async Task<IViewComponentResult> InvokeAsync()
    {
        var menu = await MenuManager.GetMainMenuAsync();
        var currentPath = HttpContext.Request.Path.Value ?? "/";

        SetMenuItemActiveCssClass(currentPath, menu.Items);

        return View("~/Themes/AdminLte/Components/Sidebar/Default.cshtml", menu);
    }

    private static bool SetMenuItemActiveCssClass(
        string currentPath,
        ApplicationMenuItemList menuItems
    )
    {
        var hasActiveItem = false;

        foreach (var menuItem in menuItems)
        {
            var isCurrentItem = IsCurrentUrl(currentPath, menuItem.Url);
            var hasActiveChild =
                menuItem.Items.Any() && SetMenuItemActiveCssClass(currentPath, menuItem.Items);

            if (isCurrentItem)
            {
                AddCssClass(menuItem, "active");
            }

            if (hasActiveChild)
            {
                AddCssClass(menuItem, "active");
                AddCssClass(menuItem, "menu-open");
            }

            if (isCurrentItem || hasActiveChild)
            {
                hasActiveItem = true;
            }
        }

        return hasActiveItem;
    }

    private static void AddCssClass(ApplicationMenuItem menuItem, string cssClass)
    {
        var existingCssClass = menuItem.CssClass ?? string.Empty;
        var classes = existingCssClass.Split([' '], StringSplitOptions.RemoveEmptyEntries).ToList();

        if (!classes.Contains(cssClass))
        {
            classes.Add(cssClass);
        }

        menuItem.CssClass = string.Join(" ", classes);
    }

    private static bool IsCurrentUrl(string currentPath, string? menuItemUrl)
    {
        if (string.IsNullOrWhiteSpace(menuItemUrl) || menuItemUrl == "#")
        {
            return false;
        }

        if (
            menuItemUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || menuItemUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
        )
        {
            return false;
        }

        var normalizedCurrentPath = Normalize(currentPath);
        var normalizedMenuItemUrl = Normalize(menuItemUrl);

        return string.Equals(
                normalizedCurrentPath,
                normalizedMenuItemUrl,
                StringComparison.OrdinalIgnoreCase
            )
            || string.Equals(
                normalizedCurrentPath,
                $"{normalizedMenuItemUrl}/index",
                StringComparison.OrdinalIgnoreCase
            )
            || string.Equals(
                $"{normalizedCurrentPath}/index",
                normalizedMenuItemUrl,
                StringComparison.OrdinalIgnoreCase
            );
    }

    private static string Normalize(string url)
    {
        url = url.Trim();

        if (url.StartsWith("~/"))
        {
            url = url[1..];
        }

        if (!url.StartsWith('/'))
        {
            url = $"/{url}";
        }

        return url.TrimEnd('/');
    }
}
