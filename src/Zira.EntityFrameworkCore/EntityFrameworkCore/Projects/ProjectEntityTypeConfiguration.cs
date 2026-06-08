using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Zira.EntityFrameworkCore.Extensions;
using Zira.Projects;

namespace Zira.EntityFrameworkCore.Projects;

internal class ProjectEntityTypeConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable(ZiraConsts.DbTablePrefix + "Projects", ZiraConsts.DbSchema);
        builder.ConfigureByConvention(); //auto configure for the base class props
        builder.ConfigureWithUserConvention();
        builder.ConfigureEnumsByConvention();
    }
}
