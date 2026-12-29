using ConcertsMinimalApi.Models;
using ConcertsMinimalApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ConcertsMinimalApi.Endpoints;

// C.2: a koncertek végpontjai controller nélkül, külön fájlban.
public static class ConcertEndpoints
{
    // A Program.cs-ben: app.MapConcertEndpoints();
    public static void MapConcertEndpoints(this WebApplication app)
    {
        // A közös útvonal egyszer szerepel, a végpontok ehhez képest értendők.
        RouteGroupBuilder group = app.MapGroup("/api/concerts");

        group.MapGet("/", GetConcerts);
        group.MapGet("/{id:int}", GetConcert);
        group.MapPost("/", CreateConcert);
        group.MapPut("/{id:int}", UpdateConcert);
        group.MapPatch("/{id:int}/sold-out", MarkSoldOut);
        group.MapDelete("/{id:int}", DeleteConcert);
    }

    // GET: api/concerts?venue=rockkert&from=2027-01-01&to=2027-03-31&available=true
    // A visszatérési típus felsorolja a lehetséges válaszokat, a fordító ellenőrzi őket.
    static Results<Ok<List<Concert>>, ValidationProblem> GetConcerts(
        ConcertStore store, string? venue, DateOnly? from, DateOnly? to,
        bool available = false)
    {
        if (from is not null && to is not null && from > to)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["from"] = ["A kezdő dátum nem lehet későbbi a záró dátumnál."]
            });
        }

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
        return TypedResults.Ok(result.OrderBy(c => c.Date).ToList());
    }

    // GET: api/concerts/3
    static Results<Ok<Concert>, NotFound> GetConcert(int id,
        ConcertStore store)
    {
        Concert? concert = store.Concerts.FirstOrDefault(c => c.Id == id);
        if (concert is null)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.Ok(concert);
    }

    // POST: api/concerts
    static Created<Concert> CreateConcert(Concert concert,
        ConcertStore store)
    {
        concert.Id = store.NextId();
        store.Concerts.Add(concert);
        return TypedResults.Created($"/api/concerts/{concert.Id}", concert);
    }

    // PUT: api/concerts/3
    static Results<NoContent, NotFound, BadRequest> UpdateConcert(int id,
        Concert concert, ConcertStore store)
    {
        if (id != concert.Id)
        {
            return TypedResults.BadRequest();
        }
        Concert? existing = store.Concerts.FirstOrDefault(c => c.Id == id);
        if (existing is null)
        {
            return TypedResults.NotFound();
        }
        existing.Performer = concert.Performer;
        existing.Venue = concert.Venue;
        existing.Date = concert.Date;
        existing.TicketPrice = concert.TicketPrice;
        existing.IsSoldOut = concert.IsSoldOut;
        return TypedResults.NoContent();
    }

    // PATCH: api/concerts/3/sold-out
    static Results<NoContent, NotFound> MarkSoldOut(int id, ConcertStore store)
    {
        Concert? concert = store.Concerts.FirstOrDefault(c => c.Id == id);
        if (concert is null)
        {
            return TypedResults.NotFound();
        }
        concert.IsSoldOut = true;
        return TypedResults.NoContent();
    }

    // DELETE: api/concerts/3
    static Results<NoContent, NotFound> DeleteConcert(int id, ConcertStore store)
    {
        Concert? concert = store.Concerts.FirstOrDefault(c => c.Id == id);
        if (concert is null)
        {
            return TypedResults.NotFound();
        }
        store.Concerts.Remove(concert);
        return TypedResults.NoContent();
    }
}
