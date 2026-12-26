using OpenQiraa.Domain.Common;

namespace OpenQiraa.Domain.Entities.Progress;

public sealed class DailyVocabularyProgress : BaseEntity
{
    public string UserId { get; private set; }
    public DateOnly Date { get; private set; }
    public int KnownLemmaCount { get; private set; }

    private DailyVocabularyProgress(string userId, DateOnly date, int knownLemmaCount)
    {
        UserId = userId;
        Date = date;
        KnownLemmaCount = knownLemmaCount;
    }

    public static DailyVocabularyProgress Create(
        string userId,
        DateOnly date,
        int knownLemmaCount,
        DateOnly today
    )
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new DomainException("UserId cannot be empty or null.");
        }

        if (date > today)
        {
            throw new DomainException("Date of daily progress should not be in the future.");
        }

        if (knownLemmaCount < 0)
        {
            throw new DomainException("Known lemmas should not be below 0.");
        }

        return new DailyVocabularyProgress(userId, date, knownLemmaCount);
    }
}
