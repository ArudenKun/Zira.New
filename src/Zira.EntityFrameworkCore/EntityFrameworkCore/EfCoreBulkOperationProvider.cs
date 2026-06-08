using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EFCore.BulkExtensions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Zira.EntityFrameworkCore;

[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(IEfCoreBulkOperationProvider))]
public class EfCoreBulkOperationProvider : IEfCoreBulkOperationProvider, ITransientDependency
{
    public async Task InsertManyAsync<TDbContext, TEntity>(
        IEfCoreRepository<TEntity> repository,
        IEnumerable<TEntity> entities,
        bool autoSave,
        CancellationToken cancellationToken
    )
        where TDbContext : IEfCoreDbContext
        where TEntity : class, IEntity
    {
        var context = await repository.GetDbContextAsync();
        await context.AddRangeAsync(entities, cancellationToken: cancellationToken);
        if (autoSave)
        {
            await context.BulkSaveChangesAsync(cancellationToken: cancellationToken);
        }
    }

    public async Task UpdateManyAsync<TDbContext, TEntity>(
        IEfCoreRepository<TEntity> repository,
        IEnumerable<TEntity> entities,
        bool autoSave,
        CancellationToken cancellationToken
    )
        where TDbContext : IEfCoreDbContext
        where TEntity : class, IEntity
    {
        var context = await repository.GetDbContextAsync();
        context.UpdateRange(entities);
        if (autoSave)
        {
            await context.BulkSaveChangesAsync(cancellationToken: cancellationToken);
        }
    }

    public async Task DeleteManyAsync<TDbContext, TEntity>(
        IEfCoreRepository<TEntity> repository,
        IEnumerable<TEntity> entities,
        bool autoSave,
        CancellationToken cancellationToken
    )
        where TDbContext : IEfCoreDbContext
        where TEntity : class, IEntity
    {
        var context = await repository.GetDbContextAsync();
        context.RemoveRange(entities);
        if (autoSave)
        {
            await context.BulkSaveChangesAsync(cancellationToken: cancellationToken);
        }
    }
}
