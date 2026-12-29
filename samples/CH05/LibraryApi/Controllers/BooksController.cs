using System.ComponentModel.DataAnnotations;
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
    // GET: api/books?genre=regény&fromYear=1900&sort=year&desc=true&page=2
    [HttpGet]
    public async Task<ActionResult<List<BookDto>>> GetBooks([FromQuery] BookQuery query)
    {
        // 4.2: az IQueryable még nem kérdez le semmit; minden Where a készülő SQL része lesz.
        IQueryable<Book> books = context.Books.Include(b => b.Author);
        if (query.Genre is not null)
        {
            books = books.Where(b => b.Genre == query.Genre);
        }
        if (query.FromYear is not null)
        {
            books = books.Where(b => b.PublishedYear >= query.FromYear);
        }
        if (query.ToYear is not null)
        {
            books = books.Where(b => b.PublishedYear <= query.ToYear);
        }
        if (query.Compulsory is not null)
        {
            books = books.Where(b => b.IsCompulsory == query.Compulsory);
        }

        // A rendezés csak a felsorolt oszlopokra mehet, a kliens szövege nem kerül az SQL-be.
        IOrderedQueryable<Book> ordered = query.Sort switch
        {
            "author" => query.Desc ? books.OrderByDescending(b => b.Author.Name)
                                   : books.OrderBy(b => b.Author.Name),
            "year" => query.Desc ? books.OrderByDescending(b => b.PublishedYear)
                                 : books.OrderBy(b => b.PublishedYear),
            "pages" => query.Desc ? books.OrderByDescending(b => b.Pages)
                                  : books.OrderBy(b => b.Pages),
            _ => query.Desc ? books.OrderByDescending(b => b.Title)
                            : books.OrderBy(b => b.Title),
        };
        // Holtverseny esetén a cím dönt, így a sorrend mindig ugyanaz.
        books = ordered.ThenBy(b => b.Title);

        // 4.3: a darabszám a lapozás ELŐTTI, szűrt listáé; a kliens ebből számol oldalakat.
        int totalCount = await books.CountAsync();
        Response.Headers["X-Total-Count"] = totalCount.ToString();

        if (query.Page is not null)
        {
            books = books.Skip((query.Page.Value - 1) * query.PageSize)
                         .Take(query.PageSize);
        }
        return await books.Select(b => ToDto(b)).ToListAsync();
    }

    // GET: api/books/search?q=jókai
    [HttpGet("search")]
    public async Task<ActionResult<List<BookDto>>> SearchBooks(string? q)
    {
        // 4.1: egy betűre szinte minden könyv illeszkedne.
        if (q is null || q.Trim().Length < 2)
        {
            ModelState.AddModelError("q", "Legalább 2 karakteres keresőszöveget adj meg.");
            return ValidationProblem(ModelState);
        }
        string text = q.Trim();
        return await context.Books
            .Include(b => b.Author)
            .Where(b => b.Title.Contains(text) || b.Author.Name.Contains(text))
            .OrderBy(b => b.Title)
            .Select(b => ToDto(b))
            .ToListAsync();
    }

    // GET: api/books/stats
    [HttpGet("stats")]
    public async Task<ActionResult<LibraryStatsDto>> GetStats()
    {
        return new LibraryStatsDto
        {
            BookCount = await context.Books.CountAsync(),
            TotalCopies = await context.Books.SumAsync(b => b.Copies),
            CompulsoryCount = await context.Books.CountAsync(b => b.IsCompulsory),
            // 4.4: üres táblán az átlag, a minimum és a maximum kivételt dobna.
            AveragePages = Math.Round(await context.Books.AverageAsync(b => b.Pages), 1),
            OldestYear = await context.Books.MinAsync(b => b.PublishedYear),
            NewestYear = await context.Books.MaxAsync(b => b.PublishedYear)
        };
    }

    // GET: api/books/longest
    [HttpGet("longest")]
    public async Task<ActionResult<BookDto>> GetLongestBook()
    {
        Book? book = await context.Books
            .Include(b => b.Author)
            .OrderByDescending(b => b.Pages)
            .FirstOrDefaultAsync();
        if (book is null)
        {
            return NotFound();
        }
        return ToDto(book);
    }

    // GET: api/books/genres
    [HttpGet("genres")]
    public async Task<ActionResult<List<GenreStatsDto>>> GetGenreStats()
    {
        return await context.Books
            // 4.5: a csoportosítást az adatbázis végzi, csak az összesített sorok jönnek át.
            .GroupBy(b => b.Genre)
            .Select(g => new GenreStatsDto
            {
                Genre = g.Key,
                BookCount = g.Count(),
                TotalCopies = g.Sum(b => b.Copies),
                AveragePages = Math.Round(g.Average(b => b.Pages), 1)
            })
            .OrderByDescending(s => s.BookCount)
            .ThenBy(s => s.Genre)
            .ToListAsync();
    }

    // GET: api/books/authors?minBooks=2
    [HttpGet("authors")]
    public async Task<ActionResult<List<AuthorStatsDto>>> GetAuthorStats(int minBooks = 1)
    {
        return await context.Books
            .GroupBy(b => b.Author.Name)
            // Szűrés a csoportosítás után: SQL-ben ez a HAVING.
            .Where(g => g.Count() >= minBooks)
            .Select(g => new AuthorStatsDto
            {
                Author = g.Key,
                BookCount = g.Count()
            })
            .OrderByDescending(s => s.BookCount)
            .ThenBy(s => s.Author)
            .ToListAsync();
    }

    // GET: api/books/most-borrowed?top=5
    [HttpGet("most-borrowed")]
    public async Task<ActionResult<List<BorrowedBookDto>>> GetMostBorrowed(
        [Range(1, 20, ErrorMessage = "A top értéke 1 és 20 között lehet.")] int top = 5)
    {
        return await context.Books
            .Select(b => new BorrowedBookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author.Name,
                LoanCount = b.Loans.Count
            })
            .OrderByDescending(b => b.LoanCount)
            .ThenBy(b => b.Title)
            .Take(top)
            .ToListAsync();
    }

    // GET: api/books/5
    [HttpGet("{id:int}")]
    // A {id:int} csak számra illik, így a /books/search nem ide fut be.
    public async Task<ActionResult<BookDto>> GetBook(int id)
    {
        Book? book = await context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);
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
        // 5.1: a nem létező szerző a bemenet hibája (400), nem a keresett könyvé (404).
        Author? author = await context.Authors.FindAsync(input.AuthorId);
        if (author is null)
        {
            ModelState.AddModelError("AuthorId", "Nincs ilyen azonosítójú szerző.");
            return ValidationProblem(ModelState);
        }
        Book book = new() { Author = author };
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
        Author? author = await context.Authors.FindAsync(input.AuthorId);
        if (author is null)
        {
            ModelState.AddModelError("AuthorId", "Nincs ilyen azonosítójú szerző.");
            return ValidationProblem(ModelState);
        }
        book.Author = author;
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
        // 5.5: a külső kulcs miatt a mentés hibát dobna; előre megnézzük, és érthető 409-et
        // adunk.
        if (await context.Loans.AnyAsync(l => l.BookId == id))
        {
            return Problem(detail: "A könyvnek vannak kölcsönzései, ezért nem törölhető.",
                statusCode: StatusCodes.Status409Conflict);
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
        AuthorId = book.AuthorId,
        Author = book.Author.Name,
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
        book.AuthorId = input.AuthorId!.Value;
        book.PublishedYear = input.PublishedYear!.Value;
        book.Genre = input.Genre;
        book.Pages = input.Pages!.Value;
        book.Copies = input.Copies;
        book.IsCompulsory = input.IsCompulsory;
        book.ShelfCode = input.ShelfCode;
    }
}
