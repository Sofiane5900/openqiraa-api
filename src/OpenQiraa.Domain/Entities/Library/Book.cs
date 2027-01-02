using OpenQiraa.Domain.Common;

namespace OpenQiraa.Domain.Entities.Library;

public sealed class Book : BaseEntity
{
    public string Title { get; private set; }
    public string Author { get; private set; }
    public BookLevel Level { get; private set; }
    public Guid PublisherId { get; private set; }
    public string? CoverUrl { get; private set; }

    public Publisher? Publisher { get; private set; }

    public Book(string title, string author, BookLevel level, Guid publisherId, string? coverUrl)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("A title is required.");
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new DomainException("An author is required.");
        }

        if (!Enum.IsDefined(level))
        {
            throw new DomainException("A level is required.");
        }

        if (publisherId == Guid.Empty)
        {
            throw new DomainException("A publisher is required.");
        }

        Title = title.Trim();
        Author = author.Trim();
        Level = level;
        PublisherId = publisherId;
        CoverUrl = string.IsNullOrWhiteSpace(coverUrl) ? null : coverUrl.Trim();
    }
}
