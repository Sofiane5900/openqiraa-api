using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenQiraa.Application.Vocabulary.Lemmas.Queries;
using OpenQiraa.Application.Vocabulary.Lemmas.Queries.GetLemmaDetails;

namespace OpenQiraa.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class LemmasController : ControllerBase
{
    private readonly GetLemmaDetailsHandler _getLemmaDetails;

    public LemmasController(GetLemmaDetailsHandler getLemmaDetails)
    {
        _getLemmaDetails = getLemmaDetails;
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
}
