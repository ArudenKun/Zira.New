using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using Zira.Books;

namespace Zira;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class ZiraBookToBookDtoMapper : MapperBase<Book, BookDto>
{
    [MapProperty(nameof(Book.Creator.Name), nameof(BookDto.UserName))]
    public override partial BookDto Map(Book source);

    [MapProperty(nameof(Book.Creator.Name), nameof(BookDto.UserName))]
    public override partial void Map(Book source, BookDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Source)]
public partial class ZiraCreateUpdateBookDtoToBookMapper : MapperBase<CreateUpdateBookDto, Book>
{
    public override partial Book Map(CreateUpdateBookDto source);

    public override partial void Map(CreateUpdateBookDto source, Book destination);
}
