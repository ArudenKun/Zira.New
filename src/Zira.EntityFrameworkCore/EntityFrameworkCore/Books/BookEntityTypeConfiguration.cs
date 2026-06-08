using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Zira.Books;
using Zira.EntityFrameworkCore.Extensions;

namespace Zira.EntityFrameworkCore.Books;

internal class BookEntityTypeConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable(ZiraConsts.DbTablePrefix + "Books", ZiraConsts.DbSchema);
        builder.ConfigureByConvention(); //auto configure for the base class props
        builder.ConfigureWithUserConvention();
        builder.ConfigureEnumsByConvention();
        builder.Property(x => x.Name).IsRequired().HasMaxLength(128);

        builder
            .HasGeneratedTsVectorColumn(
                "SearchVector",
                "english",
                b => new
                {
                    b.Name,
                    b.Price,
                    b.Type,
                }
            )
            .HasIndex("SearchVector")
            .HasMethod("GIN");
    }
}
