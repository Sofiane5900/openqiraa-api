using OpenQiraa.Application.Common.Interfaces;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Application.Vocabulary.Lemmas.Commands;

public sealed class UpdateLemmaDefinitionHandler
{
    private readonly IAppDbContext _db;

    public UpdateLemmaDefinitionHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> HandleAsync(UpdateLemmaDefinitionCommand command, CancellationToken ct)
    {
        var lemma = await _db.Lemmas.FindAsync([command.Id], ct);

        if (lemma is null)
        {
            return false;
        }

        lemma.ChangeDefinition(command.Definition);

        await _db.SaveChangesAsync(ct);

        return true;
    }
}
