using ConcertsApi.Models;

namespace ConcertsApi.Services;

// A koncertek tárolója: amíg a szerver fut, a memóriában tartja őket.
public class ConcertStore
{
    // 2.2: külön számláló, így egy törölt azonosító sem kerül újra kiosztásra.
    private int lastId = 6;

    public List<Concert> Concerts { get; } =
    [
        new Concert { Id = 1, Performer = "Délibáb Expressz",
            Venue = "Rockkert", Date = new DateOnly(2026, 12, 12),
            TicketPrice = 6900 },
        new Concert { Id = 2, Performer = "Vasvirág",
            Venue = "Városi Sportcsarnok", Date = new DateOnly(2026, 12, 19),
            TicketPrice = 9900, IsSoldOut = true },
        new Concert { Id = 3, Performer = "Szélmalom Kvartett",
            Venue = "Ifjúsági Ház", Date = new DateOnly(2027, 1, 16),
            TicketPrice = 3500 },
        new Concert { Id = 4, Performer = "Neonlepke",
            Venue = "Rockkert", Date = new DateOnly(2027, 2, 6),
            TicketPrice = 5900 },
        new Concert { Id = 5, Performer = "Kósa Dóra és a Hajnal",
            Venue = "Ifjúsági Ház", Date = new DateOnly(2027, 3, 13),
            TicketPrice = 4500, IsSoldOut = true },
        new Concert { Id = 6, Performer = "Bakony Brass Band",
            Venue = "Szabadtéri Színpad", Date = new DateOnly(2027, 5, 22),
            TicketPrice = 0 },
    ];

    // Az új koncert azonosítója: eggyel nagyobb az eddigi legnagyobbnál.
    public int NextId()
    {
        lastId++;
        return lastId;
    }
}
