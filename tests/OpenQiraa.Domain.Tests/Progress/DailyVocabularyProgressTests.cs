using OpenQiraa.Domain.Common;
using OpenQiraa.Domain.Entities.Progress;

namespace OpenQiraa.Domain.Tests.Progress;

public class DailyVocabularyProgressTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithoutUserId_ThrowsDomainException(string? userId)
    {
        DateOnly today = new(2026, 12, 26);

        Action act = () =>
            DailyVocabularyProgress.Create(userId!, today, 0, today);

        DomainException exception = Should.Throw<DomainException>(act);

        exception.Message.ShouldBe("UserId cannot be empty or null.");
    }

    [Theory]
    [InlineData(1)] // tomorrow
    [InlineData(7)] // next week
    public void Create_WithFutureDate_ThrowsDomainException(int daysAhead)
    {
        DateOnly today = new(2026, 12, 26);
        DateOnly date = today.AddDays(daysAhead);

        Action act = () =>
            DailyVocabularyProgress.Create("testid", date, 0, today);

        DomainException exception = Should.Throw<DomainException>(act);

        exception.Message.ShouldBe("Date of daily progress should not be in the future.");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Create_WithNegativeKnownLemmaCount_ThrowsDomainException(int knownLemmaCount)
    {
        DateOnly today = new(2026, 12, 26);

        Action act = () =>
            DailyVocabularyProgress.Create("testid", today, knownLemmaCount, today);

        DomainException exception = Should.Throw<DomainException>(act);

        exception.Message.ShouldBe("Known lemmas should not be below 0.");
    }

    [Fact]
    public void Create_WithValidParameters_CreatesDailyVocabularyProgress()
    {
        string userId = "testid";
        DateOnly today = new(2026, 12, 26);
        DateOnly date = new(2026, 12, 24);
        int knownLemmaCount = 12;

        DailyVocabularyProgress progress = DailyVocabularyProgress.Create(
            userId,
            date,
            knownLemmaCount,
            today
        );

        progress.UserId.ShouldBe(userId);
        progress.Date.ShouldBe(date);
        progress.KnownLemmaCount.ShouldBe(knownLemmaCount);
    }

    [Fact]
    public void Create_WithTodayDate_CreatesDailyVocabularyProgress()
    {
        // Today is not in the future: the boundary date is allowed.
        DateOnly today = new(2026, 12, 26);

        DailyVocabularyProgress progress = DailyVocabularyProgress.Create(
            "testid",
            today,
            3,
            today
        );

        progress.Date.ShouldBe(today);
    }

    [Fact]
    public void Create_WithZeroKnownLemmas_CreatesDailyVocabularyProgress()
    {
        // Zero is not below 0: the boundary count is allowed.
        DateOnly today = new(2026, 12, 26);

        DailyVocabularyProgress progress = DailyVocabularyProgress.Create(
            "testid",
            today,
            0,
            today
        );

        progress.KnownLemmaCount.ShouldBe(0);
    }
}
