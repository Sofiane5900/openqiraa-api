using OpenQiraa.Domain.Common;
using OpenQiraa.Domain.Entities.Progress;

namespace OpenQiraa.Domain.Tests.Progress;

public class DailyVocabularyProgressTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithoutUserId_ThrowsDomainException(string? userId)
    {
        DateOnly today = new(2026, 12, 26);

        Action act = () =>
            new DailyVocabularyProgress(userId!, today, 0, today);

        DomainException exception = Should.Throw<DomainException>(act);

        exception.Message.ShouldBe("UserId cannot be empty or null.");
    }

    [Theory]
    [InlineData(1)] // tomorrow
    [InlineData(7)] // next week
    public void Constructor_WithFutureDate_ThrowsDomainException(int daysAhead)
    {
        DateOnly today = new(2026, 12, 26);
        DateOnly date = today.AddDays(daysAhead);

        Action act = () =>
            new DailyVocabularyProgress("testid", date, 0, today);

        DomainException exception = Should.Throw<DomainException>(act);

        exception.Message.ShouldBe("Date of daily progress should not be in the future.");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Constructor_WithNegativeKnownLemmaCount_ThrowsDomainException(int knownLemmaCount)
    {
        DateOnly today = new(2026, 12, 26);

        Action act = () =>
            new DailyVocabularyProgress("testid", today, knownLemmaCount, today);

        DomainException exception = Should.Throw<DomainException>(act);

        exception.Message.ShouldBe("Known lemmas should not be below 0.");
    }

    [Fact]
    public void Constructor_WithValidParameters_CreatesDailyVocabularyProgress()
    {
        string userId = "testid";
        DateOnly today = new(2026, 12, 26);
        DateOnly date = new(2026, 12, 24);
        int knownLemmaCount = 12;

        DailyVocabularyProgress progress = new(userId, date, knownLemmaCount, today);

        progress.UserId.ShouldBe(userId);
        progress.Date.ShouldBe(date);
        progress.KnownLemmaCount.ShouldBe(knownLemmaCount);
    }

    [Fact]
    public void Constructor_WithTodayDate_CreatesDailyVocabularyProgress()
    {
        // Today is not in the future: the boundary date is allowed.
        DateOnly today = new(2026, 12, 26);

        DailyVocabularyProgress progress = new("testid", today, 3, today);

        progress.Date.ShouldBe(today);
    }

    [Fact]
    public void Constructor_WithZeroKnownLemmas_CreatesDailyVocabularyProgress()
    {
        // Zero is not below 0: the boundary count is allowed.
        DateOnly today = new(2026, 12, 26);

        DailyVocabularyProgress progress = new("testid", today, 0, today);

        progress.KnownLemmaCount.ShouldBe(0);
    }
}
