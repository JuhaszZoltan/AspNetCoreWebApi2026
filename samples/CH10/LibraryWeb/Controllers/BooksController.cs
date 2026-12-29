using LibraryWeb.Dtos;
using LibraryWeb.Exceptions;
using LibraryWeb.Models;
using LibraryWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryWeb.Controllers;

// 10.2–10.6: a weboldal könyves lapjai. Az adatokat ugyanaz a service adja, mint az API-nak.
public class BooksController(IBookService bookService) : Controller
{
    // GET: /books?search=jókai
    public async Task<IActionResult> Index(string? search)
    {
        // A keresőmező így megőrzi a beírt szöveget.
        ViewData["Search"] = search;
        return View(await bookService.GetBooksAsync(search));
    }

    // GET: /books/details/5
    public async Task<IActionResult> Details(int id)
    {
        BookDto? book = await bookService.GetBookAsync(id);
        if (book is null)
        {
            return NotFound();
        }
        return View(book);
    }

    // GET: /books/create
    public async Task<IActionResult> Create()
    {
        await LoadAuthorsAsync();
        // 10.4: üres űrlap, kitöltött alapértékkel.
        return View(new BookInputDto { Copies = 1 });
    }

    // POST: /books/create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookInputDto input)
    {
        if (ModelState.IsValid)
        {
            try
            {
                BookDto created = await bookService.CreateBookAsync(input);
                TempData["Message"] = "A könyv felkerült a listára.";
                // Átirányítás a mentés után: a frissítés nem küldi el még egyszer az űrlapot.
                return RedirectToAction(nameof(Details),
                    new { id = created.Id });
            }
            catch (InvalidInputException ex)
            {
                // A service hibája a megfelelő mező alatt jelenik meg.
                ModelState.AddModelError(ex.Field, ex.Message);
            }
        }
        await LoadAuthorsAsync();
        return View(input);
    }

    // GET: /books/edit/5
    public async Task<IActionResult> Edit(int id)
    {
        BookDto? book = await bookService.GetBookAsync(id);
        if (book is null)
        {
            return NotFound();
        }
        await LoadAuthorsAsync();
        return View(ToInput(book));
    }

    // POST: /books/edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BookInputDto input)
    {
        if (ModelState.IsValid)
        {
            try
            {
                if (!await bookService.UpdateBookAsync(id, input))
                {
                    return NotFound();
                }
                TempData["Message"] = "A módosítás elmentve.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidInputException ex)
            {
                ModelState.AddModelError(ex.Field, ex.Message);
            }
        }
        await LoadAuthorsAsync();
        return View(input);
    }

    // GET: /books/delete/5
    public async Task<IActionResult> Delete(int id)
    {
        BookDto? book = await bookService.GetBookAsync(id);
        if (book is null)
        {
            return NotFound();
        }
        return View(book);
    }

    // POST: /books/delete/5
    [HttpPost]
    // 10.5: két Delete(int id) nem lehet egy osztályban, ezért a metódus neve más, a címe
    // ugyanaz.
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            if (!await bookService.DeleteBookAsync(id))
            {
                return NotFound();
            }
            TempData["Message"] = "A könyv törölve.";
            return RedirectToAction(nameof(Index));
        }
        catch (ConflictException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    // A lenyíló lista a HTTP-kérés végén elvész, ezért hibás űrlapnál is újra kell tölteni.
    private async Task LoadAuthorsAsync()
    {
        List<Author> authors = await bookService.GetAuthorsAsync();
        ViewBag.Authors = new SelectList(authors, "Id", "Name");
    }

    private static BookInputDto ToInput(BookDto book) => new()
    {
        Title = book.Title,
        AuthorId = book.AuthorId,
        PublishedYear = book.PublishedYear,
        Genre = book.Genre,
        Pages = book.Pages,
        Copies = book.Copies,
        IsCompulsory = book.IsCompulsory,
        ShelfCode = book.ShelfCode
    };
}
