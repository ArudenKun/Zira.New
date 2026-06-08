using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities.Events;
using Volo.Abp.EventBus;
using Volo.Abp.EventBus.Local;
using Volo.Abp.Identity;
using Zira.Permissions;

namespace Zira.Books;

[Authorize(ZiraPermissions.Books.Default)]
public partial class BookAppService
    : ApplicationService,
        IBookAppService,
        ILocalEventHandler<EntityChangedEventData<Book>>
{
    private readonly IBookRepository _repository;
    private readonly IGridifyMapper<Book> _gridifyMapper;
    private readonly ILocalEventBus _localEventBus;
    private readonly IIdentityUserRepository _identityUserRepository;

    public BookAppService(
        IBookRepository repository,
        IGridifyMapper<Book> gridifyMapper,
        ILocalEventBus localEventBus,
        IIdentityUserRepository identityUserRepository
    )
    {
        _repository = repository;
        _gridifyMapper = gridifyMapper;
        _localEventBus = localEventBus;
        _identityUserRepository = identityUserRepository;
    }

    public async Task<BookDto> GetAsync(Guid id)
    {
        var book = await _repository.GetAsync(id);
        return ObjectMapper.Map<Book, BookDto>(book);
    }

    public async Task<PagedResultDto<BookDto>> GetListAsync(GetBookListInput input)
    {
        var queryable = await _repository.GetQueryableAsync();
        var query = queryable
            .ApplyOrdering(input.Sorting.IsNullOrWhiteSpace() ? "Name" : input.Sorting)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        if (!input.Filter.IsNullOrEmpty() && !input.Filter.IsNullOrWhiteSpace())
        {
            var filter = GridifyReservedCharacters().Replace(input.Filter.Trim(), @"\$1");
            query = query.ApplyFiltering(
                $"search #=* {filter}" + $"|(startDate >= {filter},endDate <= {filter})",
                _gridifyMapper
            );
        }

        var books = await AsyncExecuter.ToListAsync(query);
        var totalCount = await AsyncExecuter.CountAsync(queryable);

        return new PagedResultDto<BookDto>(
            totalCount,
            ObjectMapper.Map<List<Book>, List<BookDto>>(books)
        );
    }

    [Authorize(ZiraPermissions.Books.Create)]
    public async Task<BookDto> CreateAsync(CreateUpdateBookDto input)
    {
        var book = ObjectMapper.Map<CreateUpdateBookDto, Book>(input);
        await _repository.InsertAsync(book, true);
        return ObjectMapper.Map<Book, BookDto>(book);
    }

    [Authorize(ZiraPermissions.Books.Edit)]
    public async Task<BookDto> UpdateAsync(Guid id, CreateUpdateBookDto input)
    {
        var book = await _repository.GetAsync(id);
        ObjectMapper.Map(input, book);
        await _repository.UpdateAsync(book);
        return ObjectMapper.Map<Book, BookDto>(book);
    }

    [Authorize(ZiraPermissions.Books.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }

    public async Task HandleEventAsync(EntityChangedEventData<Book> eventData)
    {
        var dto = ObjectMapper.Map<Book, BookDto>(eventData.Entity);
        if (eventData.Entity.CreatorId.HasValue)
        {
            var user = await _identityUserRepository.GetAsync(eventData.Entity.CreatorId.Value);
            dto.UserName = user.UserName;
        }

        await _localEventBus.PublishAsync(
            "Book.DynamicEvents",
            ObjectMapper.Map<Book, BookDto>(eventData.Entity)
        );
    }

    [GeneratedRegex(@"([(),|\\\]/i])")]
    private static partial Regex GridifyReservedCharacters();
}
