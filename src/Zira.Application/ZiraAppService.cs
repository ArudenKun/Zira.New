using Volo.Abp.Application.Services;
using Volo.Abp.EventBus.Local;
using Zira.Localization;

namespace Zira;

/* Inherit your application services from this class.
 */
public abstract class ZiraAppService : ApplicationService
{
    protected ZiraAppService()
    {
        LocalizationResource = typeof(ZiraResource);
    }

    protected ILocalEventBus LocalEventBus =>
        LazyServiceProvider.LazyGetRequiredService<ILocalEventBus>();
}
