using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OpenQiraa.Application.Common.Interfaces;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Application.Vocabulary.Lemmas.Commands.UpdateLemmaStatus;

public sealed class UpdateLemmaStatusHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<UpdateLemmaStatusHandler> _logger;

    public UpdateLemmaStatusHandler(
        IAppDbContext db,
        ICurrentUser currentUser,
        ILogger<UpdateLemmaStatusHandler> logger
    )
    {
        _db = db;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(UpdateLemmaStatusCommand command, CancellationToken ct)
    {
        var userId = _currentUser.Id
            ?? throw new UnauthorizedAccessException("User is not authenticated.");

        var userLemma = await _db.UserLemmas.FirstOrDefaultAsync(
            ul => ul.UserId == userId && ul.LemmaId == command.LemmaId,
            ct
        );

        if (userLemma is null)
        {
            var lemmaExists = await _db.Lemmas.AnyAsync(l => l.Id == command.LemmaId, ct);
            if (!lemmaExists)
            {
                return false;
            }
            userLemma = new UserLemma(userId, command.LemmaId);
            _db.UserLemmas.Add(userLemma);
        }

        userLemma.ChangeStatus(command.Status, DateTime.UtcNow);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Lemma {LemmaId} status changed to {Status} by {UserId}",
            command.LemmaId,
            command.Status,
            userId
        );

        return true;
    }
}
