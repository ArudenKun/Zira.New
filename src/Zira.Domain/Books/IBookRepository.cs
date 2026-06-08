using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Zira.Books;

public interface IBookRepository : IRepository<Book, Guid>
{
    Task<Book?> FindByNameAsync(string name);
    Task<List<Book>> SearchAsync(
        string? searchTerm,
        string? sort = null,
        int skip = 0,
        int take = 0
    );
}
