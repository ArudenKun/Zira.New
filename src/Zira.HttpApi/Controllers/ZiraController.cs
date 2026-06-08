using Microsoft.AspNetCore.Authorization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.EventBus.Local;
using Zira.Localization;

namespace Zira.Controllers;

/* Inherit your controllers from this class.
 */
[Authorize]
public abstract class ZiraController : AbpControllerBase
{
    protected ZiraController()
    {
        LocalizationResource = typeof(ZiraResource);
    }

    protected ILocalEventBus LocalEventBus =>
        LazyServiceProvider.LazyGetRequiredService<ILocalEventBus>();
    protected IDistributedEventBus DistributedEventBus =>
        LazyServiceProvider.LazyGetRequiredService<IDistributedEventBus>();
}
