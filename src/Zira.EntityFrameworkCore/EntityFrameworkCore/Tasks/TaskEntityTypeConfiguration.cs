using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Zira.EntityFrameworkCore.Extensions;
using Zira.Tasks;

namespace Zira.EntityFrameworkCore.Tasks;

internal class TaskEntityTypeConfiguration : IEntityTypeConfiguration<Task>
{
    public void Configure(EntityTypeBuilder<Task> builder)
    {
        builder.ToTable(ZiraConsts.DbTablePrefix + "Tasks", ZiraConsts.DbSchema);
        builder.ConfigureByConvention(); //auto configure for the base class props
        builder.ConfigureWithUserConvention();
        builder.ConfigureEnumsByConvention();
    }
}
