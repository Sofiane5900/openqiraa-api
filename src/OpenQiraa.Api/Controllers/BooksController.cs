using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenQiraa.Application.Library.Books.Queries;
using OpenQiraa.Application.Library.Books.Queries.GetBookById;
using OpenQiraa.Application.Library.Books.Queries.GetBooks;
using OpenQiraa.Domain.Entities.Library;

namespace OpenQiraa.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly GetBooksHandler _getBooks;
    private readonly GetBookByIdHandler _getBookById;

    public BooksController(GetBooksHandler getBooks, GetBookByIdHandler getBookById)
    {
        _getBooks = getBooks;
        _getBookById = getBookById;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookSummaryDto>>> GetBooks(
        BookLevel? level,
        CancellationToken ct
    )
    {
        var books = await _getBooks.HandleAsync(level, ct);

        return Ok(books);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookDetailsDto>> GetById(Guid id, CancellationToken ct)
    {
        var dto = await _getBookById.HandleAsync(id, ct);

        if (dto is null)
        {
            return NotFound();
        }

        return Ok(dto);
    }
}
