using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenQiraa.Application.Library.Books.Queries;
using OpenQiraa.Application.Library.Books.Queries.GetBooks;
using OpenQiraa.Domain.Entities.Library;

namespace OpenQiraa.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly GetBooksHandler _getBooks;

    public BooksController(GetBooksHandler getBooks)
    {
        _getBooks = getBooks;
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
}
