using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

// 3.3–5.5: a könyvek végpontjai; a fejezetek során bővültek.
[Route("api/[controller]")]
[ApiController]
public class BooksController(ApplicationDbContext context) : ControllerBase
{
    // GET: api/books
    [HttpGet]
    public async Task<ActionResult<List<BookDto>>> GetBooks()
    {
        return await context.Books
            .OrderBy(b => b.Title)
            .Select(b => ToDto(b))
            .ToListAsync();
    }

    // GET: api/books/5
    [HttpGet("{id:int}")]
    // A {id:int} csak számra illik, így a /books/search nem ide fut be.
    public async Task<ActionResult<BookDto>> GetBook(int id)
    {
        Book? book = await context.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }
        return ToDto(book);
    }

    // POST: api/books
    [HttpPost]
    public async Task<ActionResult<BookDto>> CreateBook(BookInputDto input)
    {
        Book book = new();
        // 3.5: a DTO-ból csak a megengedett mezők kerülnek át (nincs overposting).
        CopyInput(input, book);
        context.Books.Add(book);
        await context.SaveChangesAsync();
        // Az Id-t a mentés tölti ki, ezért jó itt a book.Id.
        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, ToDto(book));
    }

    // PUT: api/books/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBook(int id, BookInputDto input)
    {
        Book? book = await context.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }
        CopyInput(input, book);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/books/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        Book? book = await context.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }
        context.Books.Remove(book);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // 3.5: egyetlen helyen dől el, mit lát a kliens; a PurchasePrice szándékosan hiányzik.
    private static BookDto ToDto(Book book) => new()
    {
        Id = book.Id,
        Title = book.Title,
        Author = book.Author,
        PublishedYear = book.PublishedYear,
        Genre = book.Genre,
        Pages = book.Pages,
        Copies = book.Copies,
        IsCompulsory = book.IsCompulsory,
        ShelfCode = book.ShelfCode
    };

    private static void CopyInput(BookInputDto input, Book book)
    {
        book.Title = input.Title;
        book.Author = input.Author;
        book.PublishedYear = input.PublishedYear!.Value;
        book.Genre = input.Genre;
        book.Pages = input.Pages!.Value;
        book.Copies = input.Copies;
        book.IsCompulsory = input.IsCompulsory;
        book.ShelfCode = input.ShelfCode;
    }
}
