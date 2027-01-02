using OpenQiraa.Domain.Entities.Library;

namespace OpenQiraa.Application.Library.Books.Queries;

public sealed record BookSummaryDto(
    Guid Id,
    string Title,
    string Author,
    BookLevel Level,
    string? CoverUrl
);
