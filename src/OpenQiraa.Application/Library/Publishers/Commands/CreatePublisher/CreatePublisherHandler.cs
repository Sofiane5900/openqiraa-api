using Microsoft.Extensions.Logging;
using OpenQiraa.Application.Common.Interfaces;
using OpenQiraa.Domain.Entities.Library;

namespace OpenQiraa.Application.Library.Publishers.Commands.CreatePublisher;

public sealed class CreatePublisherHandler
{
    private readonly IAppDbContext _db;
    private readonly ILogger<CreatePublisherHandler> _logger;

    public CreatePublisherHandler(IAppDbContext db, ILogger<CreatePublisherHandler> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<Guid> HandleAsync(CreatePublisherCommand command, CancellationToken ct)
    {
        var publisher = new Publisher(command.Name, command.License, command.OriginalAuthor);

        _db.Publishers.Add(publisher);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Publisher {PublisherId} created",
            publisher.Id
        );

        return publisher.Id;
    }
}
