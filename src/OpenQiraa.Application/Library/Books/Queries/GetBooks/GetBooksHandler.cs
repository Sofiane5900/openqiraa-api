using Microsoft.EntityFrameworkCore;
using OpenQiraa.Application.Common.Interfaces;
using OpenQiraa.Application.Library.Books.Queries;

namespace OpenQiraa.Application.Library.Books.Queries.GetBooks;

public sealed class GetBooksHandler
{
    private readonly IAppDbContext _db;

    public GetBooksHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<List<BookSummaryDto>> HandleAsync(CancellationToken ct)
    {
        return await _db
            .Books.OrderBy(b => b.Title)
            .Select(b => new BookSummaryDto(b.Id, b.Title, b.Author, b.Level, b.CoverUrl))
            .ToListAsync(ct);
    }
}
