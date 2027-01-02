using Microsoft.EntityFrameworkCore;
using OpenQiraa.Application.Common.Interfaces;
using OpenQiraa.Application.Library.Books.Queries;
using OpenQiraa.Domain.Entities.Library;

namespace OpenQiraa.Application.Library.Books.Queries.GetBooks;

public sealed class GetBooksHandler
{
    private readonly IAppDbContext _db;

    public GetBooksHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<List<BookSummaryDto>> HandleAsync(BookLevel? level, CancellationToken ct)
    {
        return await _db
            .Books.Where(b => level == null || b.Level == level)
            .OrderBy(b => b.Title)
            .Select(b => new BookSummaryDto(b.Id, b.Title, b.Author, b.Level, b.CoverUrl))
            .ToListAsync(ct);
    }
}
