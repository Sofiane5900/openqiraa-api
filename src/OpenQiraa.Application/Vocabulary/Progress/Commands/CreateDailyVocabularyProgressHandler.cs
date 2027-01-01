using Microsoft.EntityFrameworkCore;
using OpenQiraa.Application.Common.Interfaces;
using OpenQiraa.Domain.Entities;
using OpenQiraa.Domain.Entities.Progress;

namespace OpenQiraa.Application.Vocabulary.Progress;

public sealed class CreateDailyVocabularyProgressHandler
{
    private sealed record UserKnownCount(string UserId, int KnownCount);

    private readonly IAppDbContext _db;
    private readonly TimeProvider _timeProvider;

    public CreateDailyVocabularyProgressHandler(IAppDbContext db, TimeProvider timeProvider)
    {
        _db = db;
        _timeProvider = timeProvider;
    }

    public async Task<int> HandleAsync(CancellationToken ct)
    {
        DateOnly today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);

        List<string> usersToProcess = await _db
            .UserLemmas.Select(ul => ul.UserId)
            .Distinct()
            .Where(userId =>
                !_db.DailyVocabularyProgresses.Any(p => p.UserId == userId && p.Date == today)
            )
            .ToListAsync(ct);

        Dictionary<string, int> knownCountByUser = await _db
            .UserLemmas.Where(ul =>
                ul.Status == LemmaStatus.Known && usersToProcess.Contains(ul.UserId)
            )
            .GroupBy(ul => ul.UserId)
            .ToDictionaryAsync(group => group.Key, group => group.Count(), ct);

        foreach (string userId in usersToProcess)
        {
            int knownCount = knownCountByUser.GetValueOrDefault(userId, 0);
            _db.DailyVocabularyProgresses.Add(
                new DailyVocabularyProgress(userId, today, knownCount, today)
            );
        }

        await _db.SaveChangesAsync(ct);
        return usersToProcess.Count;
    }
}
