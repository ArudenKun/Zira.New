using System;
using Gridify;
using Microsoft.EntityFrameworkCore;
using NpgsqlTypes;
using Zira.Books;

namespace Zira.EntityFrameworkCore.Books;

internal class BookGridifyMapper : GridifyMapper<Book>
{
    public BookGridifyMapper()
    {
        AddMap("search", (Book book) => EF.Property<NpgsqlTsVector>(book, "SearchVector"));
        AddCompositeMap(
            "startDate",
            x => DateTime.TryParse(x, out var dt) ? dt.Date : x,
            x => x.PublishDate.Date,
            x => x.CreationTime.Date
        );
        AddCompositeMap(
            "endDate",
            x => DateTime.TryParse(x, out var dt) ? dt.Date.AddDays(1) : x,
            x => x.PublishDate.Date,
            x => x.CreationTime.Date
        );
        Configuration.DefaultDateTimeKind = DateTimeKind.Utc;
        Configuration.CaseInsensitiveFiltering = true;
    }
}
