using LibraryWeb.Dtos;
using LibraryWeb.Models;

namespace LibraryWeb.Services;

// 10.6: a service szerződése; a megjegyzések a hibák jelzését írják le.
public interface IBookService
{
    Task<List<BookDto>> GetBooksAsync(string? search);

    // null, ha nincs ilyen könyv.
    Task<BookDto?> GetBookAsync(int id);

    Task<List<Author>> GetAuthorsAsync();

    // InvalidInputException, ha nincs ilyen szerző.
    Task<BookDto> CreateBookAsync(BookInputDto input);

    // false, ha nincs ilyen könyv; InvalidInputException, ha nincs ilyen szerző.
    Task<bool> UpdateBookAsync(int id, BookInputDto input);

    // false, ha nincs ilyen könyv; ConflictException, ha van kölcsönzése.
    Task<bool> DeleteBookAsync(int id);
}
