using Microsoft.AspNetCore.Mvc;
using OpenQiraa.Application.Vocabulary.Lemmas.Queries;
using OpenQiraa.Application.Vocabulary.Lemmas.Queries.GetLemmaDetails;

namespace OpenQiraa.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LemmasController : ControllerBase
{
    private readonly GetLemmaDetailsHandler _detailsHandler;

    public LemmasController(GetLemmaDetailsHandler detailsHandler)
    {
        _detailsHandler = detailsHandler;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LemmaDetailsDto>> GetById(Guid id, CancellationToken ct)
    {
        var dto = await _detailsHandler.HandleAsync(id, ct);
        if (dto is null)
        {
            return NotFound();
        }
        return Ok(dto);
    }
}
