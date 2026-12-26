using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenQiraa.Api.Authorization;
using OpenQiraa.Application.Vocabulary.Lemmas.Commands;
using OpenQiraa.Application.Vocabulary.Lemmas.Commands.UpdateLemmaStatus;
using OpenQiraa.Application.Vocabulary.Lemmas.Queries;
using OpenQiraa.Application.Vocabulary.Lemmas.Queries.GetLemmaDetails;

namespace OpenQiraa.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class LemmasController : ControllerBase
{
    private readonly GetLemmaDetailsHandler _getLemmaDetails;
    private readonly UpdateLemmaDefinitionHandler _updateLemmaDefinition;
    private readonly UpdateLemmaStatusHandler _updateLemmaStatus;

    public LemmasController(
        GetLemmaDetailsHandler getLemmaDetails,
        UpdateLemmaDefinitionHandler updateLemmaDefinition,
        UpdateLemmaStatusHandler updateLemmaStatus
    )
    {
        _getLemmaDetails = getLemmaDetails;
        _updateLemmaDefinition = updateLemmaDefinition;
        _updateLemmaStatus = updateLemmaStatus;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LemmaDetailsDto>> GetById(Guid id, CancellationToken ct)
    {
        var dto = await _getLemmaDetails.HandleAsync(id, ct);
        if (dto is null)
        {
            return NotFound();
        }
        return Ok(dto);
    }

    // TODO: add admin policy
    [Authorize(Policy = Policies.CanWriteDefinitions)]
    [HttpPut("{id:guid}/definition")]
    public async Task<ActionResult> UpdateDefinition(
        Guid id,
        UpdateLemmaDefinitionCommand command,
        CancellationToken ct
    )
    {
        if (id != command.LemmaId)
        {
            return BadRequest();
        }
        var found = await _updateLemmaDefinition.HandleAsync(command, ct);
        if (found is false)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPut("{id:guid}/status")]
    public async Task<ActionResult> UpdateStatus(
        Guid id,
        UpdateLemmaStatusCommand command,
        CancellationToken ct
    )
    {
        if (id != command.LemmaId)
        {
            return BadRequest();
        }

        var found = await _updateLemmaStatus.HandleAsync(command, ct);
        if (found is false)
        {
            return NotFound();
        }
        return NoContent();
    }
}
