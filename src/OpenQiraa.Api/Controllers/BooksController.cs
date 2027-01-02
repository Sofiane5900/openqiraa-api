using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenQiraa.Api.Authorization;
using OpenQiraa.Application.Library.Books.Commands.CreateBook;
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
    private readonly CreateBookHandler _createBook;

    public BooksController(
        GetBooksHandler getBooks,
        GetBookByIdHandler getBookById,
        CreateBookHandler createBook
    )
    {
        _getBooks = getBooks;
        _getBookById = getBookById;
        _createBook = createBook;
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

    [HttpPost]
    [Authorize(Policy = Policies.CanWriteDefinitions)]
    public async Task<ActionResult> CreateBook(
        CreateBookCommand command,
        CancellationToken ct
    )
    {
        var bookId = await _createBook.HandleAsync(command, ct);

        if (bookId is null)
        {
            return NotFound();
        }

        return CreatedAtAction(nameof(GetById), new { id = bookId }, new { id = bookId });
    }
}
