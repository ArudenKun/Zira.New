using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using Zira.Books;

namespace Zira.Web;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class ZiraWebMappers : MapperBase<BookDto, CreateUpdateBookDto>
{
    public override partial CreateUpdateBookDto Map(BookDto source);

    public override partial void Map(BookDto source, CreateUpdateBookDto destination);
}
