using ConcertsApi.Models;
using ConcertsApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConcertsApi.Controllers;

// 2.1–2.6: a CRUD-végpontok. A tárolót a konstruktor paramétere kapja meg (dependency
// injection).
[Route("api/[controller]")]
[ApiController]
public class ConcertsController(ConcertStore store) : ControllerBase
{
    // GET: api/concerts?venue=rockkert&from=2027-01-01&to=2027-03-31&available=true
    [HttpGet]
    public ActionResult<List<Concert>> GetConcerts(string? venue, DateOnly? from,
        DateOnly? to, bool available = false)
    {
        if (from is not null && to is not null && from > to)
        {
            // 2.6: a két dátum viszonyát attribútum nem ellenőrzi, a hibát kézzel adjuk hozzá.
            ModelState.AddModelError("from",
                "A kezdő dátum nem lehet későbbi a záró dátumnál.");
            return ValidationProblem(ModelState);
        }

        // A szűrők egymásra épülnek; a lista csak a ToList-nél készül el.
        IEnumerable<Concert> result = store.Concerts;
        if (venue is not null)
        {
            result = result.Where(c =>
                c.Venue.Contains(venue, StringComparison.OrdinalIgnoreCase));
        }
        if (from is not null)
        {
            result = result.Where(c => c.Date >= from);
        }
        if (to is not null)
        {
            result = result.Where(c => c.Date <= to);
        }
        if (available)
        {
            result = result.Where(c => !c.IsSoldOut);
        }
        return result.OrderBy(c => c.Date).ToList();
    }

    // GET: api/concerts/3
    [HttpGet("{id:int}")]
    public ActionResult<Concert> GetConcert(int id)
    {
        Concert? concert = store.Concerts.FirstOrDefault(c => c.Id == id);
        if (concert is null)
        {
            return NotFound();
        }
        return concert;
    }

    // POST: api/concerts
    [HttpPost]
    public ActionResult<Concert> CreateConcert(Concert concert)
    {
        // 2.2: az azonosítót a szerver adja, a kérésben küldött érték nem számít.
        concert.Id = store.NextId();
        store.Concerts.Add(concert);
        // 201, a Location fejlécben az új koncert címe.
        return CreatedAtAction(nameof(GetConcert), new { id = concert.Id }, concert);
    }

    // PUT: api/concerts/3
    [HttpPut("{id:int}")]
    public IActionResult UpdateConcert(int id, Concert concert)
    {
        // 2.4: az útvonal és a törzs azonosítója nem mondhat ellent egymásnak.
        if (id != concert.Id)
        {
            return BadRequest();
        }
        Concert? existing = store.Concerts.FirstOrDefault(c => c.Id == id);
        if (existing is null)
        {
            return NotFound();
        }
        // A PUT a teljes elemet lecseréli, ezért minden mezőt átmásolunk.
        existing.Performer = concert.Performer;
        existing.Venue = concert.Venue;
        existing.Date = concert.Date;
        existing.TicketPrice = concert.TicketPrice;
        existing.IsSoldOut = concert.IsSoldOut;
        return NoContent();
    }

    // PATCH: api/concerts/3/sold-out
    [HttpPatch("{id:int}/sold-out")]
    public IActionResult MarkSoldOut(int id)
    {
        Concert? concert = store.Concerts.FirstOrDefault(c => c.Id == id);
        if (concert is null)
        {
            return NotFound();
        }
        // 2.5: a PATCH egyetlen dolgot változtat, törzs nem is kell hozzá.
        concert.IsSoldOut = true;
        return NoContent();
    }

    // DELETE: api/concerts/3
    [HttpDelete("{id:int}")]
    public IActionResult DeleteConcert(int id)
    {
        Concert? concert = store.Concerts.FirstOrDefault(c => c.Id == id);
        if (concert is null)
        {
            return NotFound();
        }
        store.Concerts.Remove(concert);
        return NoContent();
    }
}
