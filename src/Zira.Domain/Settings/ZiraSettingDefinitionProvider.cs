using Volo.Abp.Settings;
using Volo.Abp.Users;

namespace Zira.Settings;

public class ZiraSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(ZiraSettings.MySetting1));

        context.Add([
            new SettingDefinition("", "").WithProviders(UserSettingValueProvider.ProviderName),
        ]);
    }
}
