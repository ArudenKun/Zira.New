using System;
using System.Collections.Generic;
using System.Linq;
using Gridify;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.DependencyInjection;

namespace Zira.EntityFrameworkCore.Gridify;

public class GridifyMapperConventionalRegistrar : DefaultConventionalRegistrar
{
    protected override bool IsConventionalRegistrationDisabled(Type type) =>
        !type.GetInterfaces()
            .Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IGridifyMapper<>))
        || base.IsConventionalRegistrationDisabled(type);

    protected override ServiceLifetime? GetDefaultLifeTimeOrNull(Type type) =>
        ServiceLifetime.Transient;

    protected override List<Type> GetExposedServiceTypes(Type type) =>
        [typeof(IGridifyMapper<>).MakeGenericType(GetFirstGenericArgumentOrNull(type, 1)!)];

    private static Type? GetFirstGenericArgumentOrNull(Type type, int depth)
    {
        while (true)
        {
            const int maxFindDepth = 8;

            if (depth >= maxFindDepth)
            {
                return null;
            }

            if (type.IsGenericType && type.GetGenericArguments().Length >= 1)
            {
                return type.GetGenericArguments()[0];
            }

            type = type.BaseType!;
            depth += 1;
        }
    }
}
