using OpenQiraa.Domain.Entities.Library;

namespace OpenQiraa.Application.Library.Books.Queries;

public sealed record BookDetailsDto(
    Guid Id,
    string Title,
    string Author,
    BookLevel Level,
    string? CoverUrl,
    string PublisherName,
    string License,
    string? OriginalAuthor
);
