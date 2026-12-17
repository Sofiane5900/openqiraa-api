using Microsoft.EntityFrameworkCore;
using OpenQiraa.Application.Common.Interfaces;

namespace OpenQiraa.Application.Vocabulary.Lemmas.Queries.GetLemmaDetails;

public sealed class GetLemmaDetailsHandler
{
    private readonly IAppDbContext _db;

    public GetLemmaDetailsHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<LemmaDetailsDto?> HandleAsync(Guid id, CancellationToken ct)
    {
        return await _db
            .Lemmas.Where(l => l.Id == id)
            .Select(l => new LemmaDetailsDto(
                l.Id,
                l.ArabicText,
                l.Definition,
                l.Root!.ArabicLetters
            ))
            .FirstOrDefaultAsync(ct);
    }
}
