using OpenQiraa.Domain.Common;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Domain.Tests.Vocabulary;

public class UserLemmaTests
{
    [Fact]
    public void Constructor_WithoutUserId_ThrowsDomainException()
    {
        Action act = () => new UserLemma("", Guid.NewGuid());

        Should.Throw<DomainException>(act);
    }

    [Fact]
    public void Constructor_WithoutLemmaId_ThrowsDomainException()
    {
        Action act = () => new UserLemma(" ", Guid.Empty);

        Should.Throw<DomainException>(act);
    }

    [Fact]
    public void Constructor_WithValidParameters_CreatesUserLemma()
    {
        string userId = "testid";
        Guid lemmaId = Guid.NewGuid();

        UserLemma userLemma = new(userId, lemmaId);

        userLemma.UserId.ShouldBe(userId);
        userLemma.LemmaId.ShouldBe(lemmaId);
        userLemma.Status.ShouldBe(LemmaStatus.New);
    }

    [Theory]
    [InlineData(LemmaStatus.New)]
    [InlineData(LemmaStatus.Learning1)]
    [InlineData(LemmaStatus.Ignore)]
    public void ChangeStatus_WithSameStatus_DoesNotChangeStatusChangedAt(LemmaStatus status)
    {
        UserLemma userLemma = new("test", Guid.NewGuid());
        // first status assignation
        userLemma.ChangeStatus(status, userLemma.StatusChangedAt.AddHours(1));
        DateTime dateTime = userLemma.StatusChangedAt;
        // assigning new status
        userLemma.ChangeStatus(status, userLemma.StatusChangedAt.AddHours(2));

        userLemma.StatusChangedAt.ShouldBe(dateTime);
    }

    [Theory]
    [InlineData((LemmaStatus)123)]
    [InlineData((LemmaStatus)99)]
    [InlineData((LemmaStatus)34)]
    public void ChangeStatus_WithUndefinedStatus_ThrowsExceptionAndLeavesStateUnchanged(
        LemmaStatus status
    )
    {
        UserLemma userLemma = new("test", Guid.NewGuid());
        LemmaStatus currentStatus = userLemma.Status;
        DateTime currentDate = userLemma.StatusChangedAt;
        Action act = () => userLemma.ChangeStatus(status, userLemma.StatusChangedAt.AddHours(1));

        Should.Throw<ArgumentOutOfRangeException>(act);
        userLemma.Status.ShouldBe(currentStatus);
        userLemma.StatusChangedAt.ShouldBe(currentDate);
    }

    [Theory]
    [InlineData(LemmaStatus.Learning1)]
    [InlineData(LemmaStatus.Ignore)]
    public void ChangeStatus_WithNewStatus_ChangesStatus(LemmaStatus status)
    {
        UserLemma userLemma = new("test", Guid.NewGuid());
        userLemma.ChangeStatus(status, userLemma.StatusChangedAt.AddHours(1));

        userLemma.Status.ShouldBe(status);
    }

    [Theory]
    [InlineData(LemmaStatus.Ignore)]
    [InlineData(LemmaStatus.Known)]
    [InlineData(LemmaStatus.Learning3)]
    public void ChangeStatus_WithNewStatus_ChangesStatusChangedAt(LemmaStatus status)
    {
        UserLemma userLemma = new("test", Guid.NewGuid());
        DateTime newDate = userLemma.StatusChangedAt.AddHours(1);

        userLemma.ChangeStatus(status, newDate);

        userLemma.StatusChangedAt.ShouldBe(newDate);
    }

    [Fact]
    public void Constructor_WithNullUserId_ThrowsDomainException()
    {
        Action act = () => new UserLemma(null!, Guid.NewGuid());

        DomainException exception = Should.Throw<DomainException>(act);

        exception.Message.ShouldBe("A user is required.");
    }

    [Fact]
    public void Constructor_WithValidParameters_SetsStatusChangedAtCloseToUtcNow()
    {
        DateTime before = DateTime.UtcNow.AddMinutes(-5);
        DateTime after = DateTime.UtcNow.AddMinutes(5);

        UserLemma userLemma = new("test", Guid.NewGuid());

        userLemma.StatusChangedAt.ShouldBeInRange(before, after);
    }
}
