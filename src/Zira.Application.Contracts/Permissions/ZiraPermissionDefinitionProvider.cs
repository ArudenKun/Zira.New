using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Zira.Localization;

namespace Zira.Permissions;

public class ZiraPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var ziraGroup = context.AddGroup(ZiraPermissions.GroupName);

        var booksPermission = ziraGroup.AddPermission(
            ZiraPermissions.Books.Default,
            L("Permission:Books")
        );
        booksPermission.AddChild(ZiraPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(ZiraPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(ZiraPermissions.Books.Delete, L("Permission:Books.Delete"));

        ziraGroup.AddPermission(ZiraPermissions.Workspaces.Default, FixedL("Workspace"));
        ziraGroup.AddPermission(ZiraPermissions.Workspaces.Management, FixedL("Management"));
        context.AddResourcePermission(
            ZiraPermissions.Workspaces.Resources.Edit,
            ZiraPermissions.Workspaces.Resources.Name,
            ZiraPermissions.Workspaces.Management,
            FixedL("Edit")
        );
        context.AddResourcePermission(
            ZiraPermissions.Workspaces.Resources.Delete,
            ZiraPermissions.Workspaces.Resources.Name,
            ZiraPermissions.Workspaces.Management,
            FixedL("Delete")
        );
    }

    private static LocalizableString L(string name) => LocalizableString.Create<ZiraResource>(name);

    private static FixedLocalizableString FixedL(string name) => new(name);
}
