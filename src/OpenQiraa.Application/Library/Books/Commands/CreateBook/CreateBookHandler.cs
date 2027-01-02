using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OpenQiraa.Application.Common.Interfaces;
using OpenQiraa.Domain.Entities.Library;

namespace OpenQiraa.Application.Library.Books.Commands.CreateBook;

public sealed class CreateBookHandler
{
    private readonly IAppDbContext _db;
    private readonly ILogger<CreateBookHandler> _logger;

    public CreateBookHandler(IAppDbContext db, ILogger<CreateBookHandler> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<Guid?> HandleAsync(CreateBookCommand command, CancellationToken ct)
    {
        var book = new Book(
            command.Title,
            command.Author,
            command.Level,
            command.PublisherId,
            command.CoverUrl
        );

        var publisherExists = await _db.Publishers.AnyAsync(p => p.Id == command.PublisherId, ct);
        if (!publisherExists)
        {
            return null;
        }

        _db.Books.Add(book);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Book {BookId} created",
            book.Id
        );

        return book.Id;
    }
}
