using OpenQiraa.Domain.Common;

namespace OpenQiraa.Domain.Entities.Library;

public sealed class Publisher : BaseEntity
{
    public string Name { get; private set; }
    public string License { get; private set; }
    public string? OriginalAuthor { get; private set; }

    public Publisher(string name, string license, string? originalAuthor)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A publisher name is required.");
        }

        if (string.IsNullOrWhiteSpace(license))
        {
            throw new DomainException("A license is required.");
        }

        Name = name.Trim();
        License = license.Trim();
        OriginalAuthor = string.IsNullOrWhiteSpace(originalAuthor)
            ? null
            : originalAuthor.Trim();
    }
}
