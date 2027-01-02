using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenQiraa.Api.Authorization;
using OpenQiraa.Application.Library.Publishers.Commands.CreatePublisher;

namespace OpenQiraa.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PublishersController : ControllerBase
{
    private readonly CreatePublisherHandler _createPublisher;

    public PublishersController(CreatePublisherHandler createPublisher)
    {
        _createPublisher = createPublisher;
    }

    [HttpPost]
    [Authorize(Policy = Policies.CanWriteDefinitions)]
    public async Task<ActionResult> CreatePublisher(
        CreatePublisherCommand command,
        CancellationToken ct
    )
    {
        var publisherId = await _createPublisher.HandleAsync(command, ct);

        return Created($"/api/publishers/{publisherId}", new { id = publisherId });
    }
}
