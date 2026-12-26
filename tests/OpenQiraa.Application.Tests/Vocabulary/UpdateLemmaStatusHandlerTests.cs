using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using OpenQiraa.Application.Common.Interfaces;
using OpenQiraa.Application.Vocabulary.Lemmas.Commands.UpdateLemmaStatus;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Application.Tests.Vocabulary;

public sealed class UpdateLemmaStatusHandlerTests
{
    private readonly Mock<IAppDbContext> _db = new();
    private readonly Mock<ICurrentUser> _currentUser = new();

    [Fact]
    public async Task HandleAsync_WhenUserIsNotAuthenticated_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        _currentUser.Setup(u => u.Id).Returns((string?)null);
        var handler = new UpdateLemmaStatusHandler(
            _db.Object,
            _currentUser.Object,
            NullLogger<UpdateLemmaStatusHandler>.Instance
        );
        var command = new UpdateLemmaStatusCommand(Guid.NewGuid(), LemmaStatus.Learning1);

        // Act
        var exception = await Should.ThrowAsync<UnauthorizedAccessException>(
            () => handler.HandleAsync(command, CancellationToken.None)
        );

        // Assert
        exception.Message.ShouldBe("User is not authenticated.");
        _db.Verify(db => db.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
