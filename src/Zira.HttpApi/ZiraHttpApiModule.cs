using System.Collections.Generic;
using System.Text.Json.Serialization;
using Localization.Resources.AbpUi;
using Microsoft.AspNetCore.Http.Json;
using Volo.Abp.Account;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement.HttpApi;
using Volo.Abp.SettingManagement;
using Zira.Localization;

namespace Zira;

[DependsOn(
    typeof(ZiraApplicationContractsModule),
    typeof(AbpPermissionManagementHttpApiModule),
    typeof(AbpSettingManagementHttpApiModule),
    typeof(AbpAccountHttpApiModule),
    typeof(AbpIdentityHttpApiModule),
    typeof(AbpFeatureManagementHttpApiModule)
)]
public class ZiraHttpApiModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        ConfigureLocalization();

        Configure<JsonOptions>(options =>
            options.SerializerOptions.Converters.AddIfNotContains(new JsonStringEnumConverter())
        );
    }

    private void ConfigureLocalization()
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources.Get<ZiraResource>().AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
