using System;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Events;
using Volo.Abp.EventBus;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.EventBus.Local;
using Volo.Abp.Guids;
using Volo.Abp.ObjectMapping;

namespace Zira;

public abstract class ZiraEntityChangedEventHandler<TEntity>
    : ZiraEntityChangedEventHandler<TEntity, Guid>
    where TEntity : IEntity<Guid>;

public abstract class ZiraEntityChangedEventHandler<TEntity, TId>
    : ILocalEventHandler<EntityCreatedEventData<TEntity>>,
        ILocalEventHandler<EntityUpdatedEventData<TEntity>>,
        ILocalEventHandler<EntityDeletedEventData<TEntity>>,
        ITransientDependency
    where TEntity : IEntity<TId>
{
    public required IAbpLazyServiceProvider LazyServiceProvider { get; init; }

    protected IObjectMapper ObjectMapper =>
        LazyServiceProvider.LazyGetRequiredService<IObjectMapper>();

    protected IGuidGenerator GuidGenerator =>
        LazyServiceProvider.LazyGetRequiredService<IGuidGenerator>();
    protected ILocalEventBus LocalEventBus =>
        LazyServiceProvider.LazyGetRequiredService<ILocalEventBus>();
    protected IDistributedEventBus DistributedEventBus =>
        LazyServiceProvider.LazyGetRequiredService<IDistributedEventBus>();

    public abstract Task HandleEventAsync(EntityCreatedEventData<TEntity> eventData);

    public abstract Task HandleEventAsync(EntityUpdatedEventData<TEntity> eventData);

    public abstract Task HandleEventAsync(EntityDeletedEventData<TEntity> eventData);
}
