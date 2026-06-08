using Volo.Abp.Identity.Settings;
using Volo.Abp.Settings;

namespace Zira.Identity;

public class ChangeIdentityPasswordPolicySettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        var requireNonAlphanumeric = context.GetOrNull(
            IdentitySettingNames.Password.RequireNonAlphanumeric
        );
        requireNonAlphanumeric?.DefaultValue = bool.FalseString;

        var requireLowercase = context.GetOrNull(IdentitySettingNames.Password.RequireLowercase);
        requireLowercase?.DefaultValue = bool.FalseString;

        var requireUppercase = context.GetOrNull(IdentitySettingNames.Password.RequireUppercase);
        requireUppercase?.DefaultValue = bool.FalseString;

        var requireDigit = context.GetOrNull(IdentitySettingNames.Password.RequireDigit);
        requireDigit?.DefaultValue = bool.FalseString;
    }
}
