using LibraryWeb.Dtos;
using LibraryWeb.Exceptions;
using LibraryWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryWeb.Controllers;

// 10.6: ugyanaz a service JSON-ként; a [Route] miatt a neve ellenére /api/books a címe.
[Route("api/books")]
[ApiController]
public class BooksApiController(IBookService bookService) : ControllerBase
{
    // GET: api/books?search=jókai
    [HttpGet]
    public async Task<ActionResult<List<BookDto>>> GetBooks(string? search)
    {
        return await bookService.GetBooksAsync(search);
    }

    // GET: api/books/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetBook(int id)
    {
        BookDto? book = await bookService.GetBookAsync(id);
        if (book is null)
        {
            return NotFound();
        }
        return book;
    }

    // POST: api/books
    [HttpPost]
    public async Task<ActionResult<BookDto>> CreateBook(BookInputDto input)
    {
        try
        {
            BookDto created = await bookService.CreateBookAsync(input);
            return CreatedAtAction(nameof(GetBook),
                new { id = created.Id }, created);
        }
        catch (InvalidInputException ex)
        {
            ModelState.AddModelError(ex.Field, ex.Message);
            return ValidationProblem(ModelState);
        }
    }

    // PUT: api/books/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBook(int id, BookInputDto input)
    {
        try
        {
            if (!await bookService.UpdateBookAsync(id, input))
            {
                return NotFound();
            }
            return NoContent();
        }
        catch (InvalidInputException ex)
        {
            ModelState.AddModelError(ex.Field, ex.Message);
            return ValidationProblem(ModelState);
        }
    }

    // DELETE: api/books/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        try
        {
            if (!await bookService.DeleteBookAsync(id))
            {
                return NotFound();
            }
            return NoContent();
        }
        catch (ConflictException ex)
        {
            return Problem(detail: ex.Message,
                statusCode: StatusCodes.Status409Conflict);
        }
    }
}
