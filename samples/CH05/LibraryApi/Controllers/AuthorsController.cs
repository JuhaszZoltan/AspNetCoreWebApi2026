using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

// 5.2: a szerzők végpontjai.
[Route("api/[controller]")]
[ApiController]
public class AuthorsController(ApplicationDbContext context) : ControllerBase
{
    // GET: api/authors
    [HttpGet]
    public async Task<ActionResult<List<AuthorDto>>> GetAuthors()
    {
        return await AuthorDtos().OrderBy(a => a.Name).ToListAsync();
    }

    // GET: api/authors/6
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDto>> GetAuthor(int id)
    {
        AuthorDto? author = await AuthorDtos().FirstOrDefaultAsync(a => a.Id == id);
        if (author is null)
        {
            return NotFound();
        }
        return author;
    }

    // GET: api/authors/6/books
    [HttpGet("{id:int}/books")]
    public async Task<ActionResult<List<BookDto>>> GetAuthorBooks(int id)
    {
        // Ismeretlen szerzőre 404, könyv nélküli szerzőre üres lista: a kettő nem ugyanaz.
        if (!await context.Authors.AnyAsync(a => a.Id == id))
        {
            return NotFound();
        }
        return await context.Books
            .Where(b => b.AuthorId == id)
            .OrderBy(b => b.PublishedYear)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                AuthorId = b.AuthorId,
                Author = b.Author.Name,
                PublishedYear = b.PublishedYear,
                Genre = b.Genre,
                Pages = b.Pages,
                Copies = b.Copies,
                IsCompulsory = b.IsCompulsory,
                ShelfCode = b.ShelfCode
            })
            .ToListAsync();
    }

    // POST: api/authors
    [HttpPost]
    public async Task<ActionResult<AuthorDto>> CreateAuthor(AuthorInputDto input)
    {
        Author author = new()
        {
            Name = input.Name,
            BirthYear = input.BirthYear,
            Nationality = input.Nationality
        };
        context.Authors.Add(author);
        await context.SaveChangesAsync();
        AuthorDto created = await AuthorDtos().FirstAsync(a => a.Id == author.Id);
        return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, created);
    }

    // DELETE: api/authors/6
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAuthor(int id)
    {
        Author? author = await context.Authors.FindAsync(id);
        if (author is null)
        {
            return NotFound();
        }
        // 5.5: ütközés a meglévő adatokkal, ezért 409.
        if (await context.Books.AnyAsync(b => b.AuthorId == id))
        {
            return Problem(detail: "A szerzőnek vannak könyvei, ezért nem törölhető.",
                statusCode: StatusCodes.Status409Conflict);
        }
        context.Authors.Remove(author);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // A szerzők DTO-vá alakított lekérdezése: a hívó még szűrhet és rendezhet rajta.
    private IQueryable<AuthorDto> AuthorDtos() =>
        context.Authors.Select(a => new AuthorDto
        {
            Id = a.Id,
            Name = a.Name,
            BirthYear = a.BirthYear,
            Nationality = a.Nationality,
            BookCount = a.Books.Count
        });
}
