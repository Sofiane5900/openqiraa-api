namespace OpenQiraa.Application.Library.Publishers.Commands.CreatePublisher;

public sealed record CreatePublisherCommand(
    string Name,
    string License,
    string? OriginalAuthor
);
