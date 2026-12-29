using LibraryWeb.Data;
using LibraryWeb.Dtos;
using LibraryWeb.Exceptions;
using LibraryWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryWeb.Services;

// 10.6: a könyvek közös logikája a weboldal és az API alatt.
public class BookService(ApplicationDbContext context) : IBookService
{
    public async Task<List<BookDto>> GetBooksAsync(string? search)
    {
        IQueryable<Book> books = context.Books.Include(b => b.Author);
        if (!string.IsNullOrWhiteSpace(search))
        {
            string text = search.Trim();
            books = books.Where(b => b.Title.Contains(text)
                                  || b.Author.Name.Contains(text));
        }
        return await books
            .OrderBy(b => b.Title)
            .Select(b => ToDto(b))
            .ToListAsync();
    }

    public async Task<BookDto?> GetBookAsync(int id)
    {
        Book? book = await context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);
        return book is null ? null : ToDto(book);
    }

    public async Task<List<Author>> GetAuthorsAsync()
    {
        return await context.Authors.OrderBy(a => a.Name).ToListAsync();
    }

    public async Task<BookDto> CreateBookAsync(BookInputDto input)
    {
        Author author = await FindAuthorAsync(input.AuthorId);
        Book book = new() { Author = author };
        CopyInput(input, book);
        context.Books.Add(book);
        await context.SaveChangesAsync();
        return ToDto(book);
    }

    public async Task<bool> UpdateBookAsync(int id, BookInputDto input)
    {
        Book? book = await context.Books.FindAsync(id);
        if (book is null)
        {
            return false;
        }
        book.Author = await FindAuthorAsync(input.AuthorId);
        CopyInput(input, book);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        Book? book = await context.Books.FindAsync(id);
        if (book is null)
        {
            return false;
        }
        if (await context.Loans.AnyAsync(l => l.BookId == id))
        {
            throw new ConflictException(
                "A könyvnek vannak kölcsönzései, ezért nem törölhető.");
        }
        context.Books.Remove(book);
        await context.SaveChangesAsync();
        return true;
    }

    private async Task<Author> FindAuthorAsync(int? authorId)
    {
        return await context.Authors.FindAsync(authorId)
            ?? throw new InvalidInputException(nameof(BookInputDto.AuthorId),
                "Nincs ilyen azonosítójú szerző.");
    }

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
        book.PublishedYear = input.PublishedYear!.Value;
        book.Genre = input.Genre;
        book.Pages = input.Pages!.Value;
        book.Copies = input.Copies!.Value;
        book.IsCompulsory = input.IsCompulsory;
        book.ShelfCode = input.ShelfCode;
    }
}
