using Volo.Abp.Application.Dtos;

namespace Zira.Books;

public class GetBookListInput : ExtensiblePagedAndSortedResultRequestDto
{
    public virtual string? Filter { get; set; }
}
