using Microsoft.Extensions.Logging;
using OpenQiraa.Application.Common.Interfaces;

namespace OpenQiraa.Application.Vocabulary.Lemmas.Commands;

public sealed class UpdateLemmaDefinitionHandler
{
    private readonly IAppDbContext _db;
    private readonly ILogger<UpdateLemmaDefinitionHandler> _logger;

    public UpdateLemmaDefinitionHandler(
        IAppDbContext db,
        ILogger<UpdateLemmaDefinitionHandler> logger
    )
    {
        _db = db;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(UpdateLemmaDefinitionCommand command, CancellationToken ct)
    {
        var lemma = await _db.Lemmas.FindAsync([command.LemmaId], ct);

        if (lemma is null)
        {
            return false;
        }

        lemma.ChangeDefinition(command.Definition);

        await _db.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Lemma {LemmaId} definition updated to {Definition}",
            command.LemmaId,
            command.Definition
        );

        return true;
    }
}
