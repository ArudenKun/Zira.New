using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gridify;
using Microsoft.EntityFrameworkCore;
using NpgsqlTypes;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Zira.Books;

namespace Zira.EntityFrameworkCore.Books;

public class EfCoreBookRepository : EfCoreRepository<ZiraDbContext, Book, Guid>, IBookRepository
{
    public EfCoreBookRepository(IDbContextProvider<ZiraDbContext> dbContextProvider)
        : base(dbContextProvider) { }

    public async Task<Book?> FindByNameAsync(string name)
    {
        var dbSet = await GetDbSetAsync();
        return dbSet.FirstOrDefault(x => x.Name == name);
    }

    public async Task<List<Book>> SearchAsync(
        string? searchTerm,
        string? sort = null,
        int skip = 0,
        int take = 10
    )
    {
        var query = await GetQueryableAsync();
        if (!searchTerm.IsNullOrEmpty() && !searchTerm.IsNullOrWhiteSpace())
        {
            var mapper = new GridifyMapper<Book>().AddMap(
                "Search",
                (Book x) => EF.Property<NpgsqlTsVector>(x, "SearchVector")
            );
            query = query.ApplyFiltering($"search #=* {searchTerm}", mapper);
        }

        return await query
            .ApplyOrdering(sort.IsNullOrWhiteSpace() ? "Name" : sort)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }
}
