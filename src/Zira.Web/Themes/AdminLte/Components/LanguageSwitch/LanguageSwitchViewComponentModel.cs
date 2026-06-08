using System.Collections.Generic;
using Volo.Abp.Localization;

namespace Zira.Web.Themes.AdminLte.Components.LanguageSwitch;

public class LanguageSwitchViewComponentModel
{
    public LanguageInfo CurrentLanguage { get; set; }

    public List<LanguageInfo> OtherLanguages { get; set; }
}
