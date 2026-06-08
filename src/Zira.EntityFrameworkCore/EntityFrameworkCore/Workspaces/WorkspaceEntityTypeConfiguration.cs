using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Zira.EntityFrameworkCore.Extensions;
using Zira.Workspaces;

namespace Zira.EntityFrameworkCore.Workspaces;

internal class WorkspaceEntityTypeConfiguration : IEntityTypeConfiguration<Workspace>
{
    public void Configure(EntityTypeBuilder<Workspace> builder)
    {
        builder.ToTable(ZiraConsts.DbTablePrefix + "Workspaces", ZiraConsts.DbSchema);
        builder.ConfigureByConvention(); //auto configure for the base class props
        builder.ConfigureWithUserConvention();
        builder.ConfigureEnumsByConvention();

        builder
            .HasMany(x => x.Users)
            .WithMany()
            .UsingEntity(x =>
                x.ToTable(ZiraConsts.DbTablePrefix + "WorkspaceUsers", ZiraConsts.DbSchema)
            );
    }
}
