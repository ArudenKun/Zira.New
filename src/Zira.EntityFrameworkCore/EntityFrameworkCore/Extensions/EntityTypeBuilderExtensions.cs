using System;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;

namespace Zira.EntityFrameworkCore.Extensions;

internal static class EntityTypeBuilderExtensions
{
    public static void ConfigureWithUserConvention<TEntity>(this EntityTypeBuilder<TEntity> b)
        where TEntity : Entity
    {
        if (b.Metadata.ClrType.IsAssignableTo(typeof(ICreationAuditedObject<>)))
        {
            b.HasOne(nameof(ICreationAuditedObject<>.Creator))
                .WithMany()
                .HasForeignKey(nameof(ICreationAuditedObject<>.CreatorId));
            b.Navigation(nameof(ICreationAuditedObject<>.Creator))
                .AutoInclude()
                .EnableLazyLoading();
        }

        if (b.Metadata.ClrType.IsAssignableTo(typeof(IModificationAuditedObject<>)))
        {
            b.HasOne(nameof(IModificationAuditedObject<>.LastModifier))
                .WithMany()
                .HasForeignKey(nameof(IModificationAuditedObject<>.LastModifierId));
            b.Navigation(nameof(IModificationAuditedObject<>.LastModifier))
                .AutoInclude()
                .EnableLazyLoading();
        }

        if (b.Metadata.ClrType.IsAssignableTo(typeof(IDeletionAuditedObject<>)))
        {
            b.HasOne(nameof(IDeletionAuditedObject<>.Deleter))
                .WithMany()
                .HasForeignKey(nameof(IDeletionAuditedObject<>.DeleterId));
            b.Navigation(nameof(IDeletionAuditedObject<>.Deleter))
                .AutoInclude()
                .EnableLazyLoading();
        }
    }

    public static void ConfigureEnumsByConvention<TEntity>(this EntityTypeBuilder<TEntity> b)
        where TEntity : Entity
    {
        b.Metadata.GetProperties()
            .Where(p => p.ClrType.IsEnum)
            .ToList()
            .ForEach(p => b.Property(p.Name).HasConversion<string>().HasMaxLength(64));
    }

    public static EntityTypeBuilder<TEntity> HasGeneratedTsVectorColumn<TEntity>(
        this EntityTypeBuilder<TEntity> entityTypeBuilder,
        string propertyName,
        string config,
        Expression<Func<TEntity, object>> includeExpression
    )
        where TEntity : class
    {
        Check.NotNull(entityTypeBuilder, nameof(entityTypeBuilder));
        Check.NotNull(propertyName, nameof(propertyName));
        Check.NotNull(config, nameof(config));
        Check.NotNull(includeExpression, nameof(includeExpression));

        entityTypeBuilder
            .Property(propertyName)
            .IsGeneratedTsVectorColumn(
                config,
                includeExpression
                    .GetPropertyAccessList()
                    .Select(EntityFrameworkMemberInfoExtensions.GetSimpleMemberName)
                    .ToArray()
            );

        return entityTypeBuilder;
    }
}
