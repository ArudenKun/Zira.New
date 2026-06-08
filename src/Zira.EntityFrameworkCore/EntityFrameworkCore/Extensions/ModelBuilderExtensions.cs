using Microsoft.EntityFrameworkCore;
using ServiceScan.SourceGenerator;

namespace Zira.EntityFrameworkCore.Extensions;

internal static partial class ModelBuilderExtensions
{
    [ScanForTypes(
        AssignableTo = typeof(IEntityTypeConfiguration<>),
        Handler = nameof(ConfigureEntitiesHandler)
    )]
    public static partial void ConfigureEntities(this ModelBuilder modelBuilder);

    private static void ConfigureEntitiesHandler<T, TEntity>(ModelBuilder modelBuilder)
        where T : IEntityTypeConfiguration<TEntity>, new()
        where TEntity : class
    {
        modelBuilder.ApplyConfiguration(new T());
    }
}
