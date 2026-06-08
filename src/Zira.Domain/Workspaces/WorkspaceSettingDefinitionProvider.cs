using Volo.Abp.Settings;

namespace Zira.Workspaces;

public class WorkspaceSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        context.Add(
            new SettingDefinition(WorkspaceSettings.Current, string.Empty).WithProviders(
                UserSettingValueProvider.ProviderName
            )
        );
    }
}
