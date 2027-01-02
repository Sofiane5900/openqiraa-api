using OpenQiraa.Domain.Entities.Library;

namespace OpenQiraa.Application.Library.Books.Commands.CreateBook;

public sealed record CreateBookCommand(
    string Title,
    string Author,
    BookLevel Level,
    Guid PublisherId,
    string? CoverUrl
);
