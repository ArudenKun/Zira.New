using System;
using System.Linq;
using System.Reflection;
using Fast.Activator;
using Riok.Mapperly.Abstractions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Guids;
using Volo.Abp.Mapperly;

namespace Zira;

public abstract class ZiraMapperBase<TSource, TDestination> : MapperBase<TSource, TDestination>
{
    public required IAbpLazyServiceProvider LazyServiceProvider { get; init; }

    protected IGuidGenerator GuidGenerator =>
        LazyServiceProvider.LazyGetRequiredService<IGuidGenerator>();

    [ObjectFactory]
    protected virtual TDestination Create()
    {
        var type = typeof(TDestination);

        // 1. Check if TDestination is assignable to IEntity<Guid>
        bool isEntity = type.IsAssignableTo(typeof(IEntity<Guid>));

        // 2. Check if any constructor has exactly one parameter of type Guid
        bool hasGuidConstructor = type.GetConstructors(
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
            )
            .Any(c =>
            {
                var parameters = c.GetParameters();
                return parameters.Length == 1 && parameters[0].ParameterType == typeof(Guid);
            });

        if (isEntity && hasGuidConstructor)
        {
            return FastActivator.CreateInstance<TDestination>(GuidGenerator.Create());
        }

        return FastActivator.CreateInstance<TDestination>();
    }
}
