using Microsoft.EntityFrameworkCore;
using OpenQiraa.Application.Common.Interfaces;
using OpenQiraa.Application.Library.Books.Queries;

namespace OpenQiraa.Application.Library.Books.Queries.GetBookById;

public sealed class GetBookByIdHandler
{
    private readonly IAppDbContext _db;

    public GetBookByIdHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<BookDetailsDto?> HandleAsync(Guid id, CancellationToken ct)
    {
        return await _db
            .Books.Where(b => b.Id == id)
            .Select(b => new BookDetailsDto(
                b.Id,
                b.Title,
                b.Author,
                b.Level,
                b.CoverUrl,
                b.Publisher!.Name,
                b.Publisher!.License,
                b.Publisher!.OriginalAuthor
            ))
            .FirstOrDefaultAsync(ct);
    }
}
