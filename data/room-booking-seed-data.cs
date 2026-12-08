using RoomBookingApi.Models;

namespace RoomBookingApi.Data;

// A kezdőadatok: az Update-Database futtatja, ha az adatbázis még üres.
public static class SeedData
{
    public static void Fill(ApplicationDbContext context)
    {
        if (context.Rooms.Any())
        {
            return;
        }

        var projector = new Equipment { Name = "projektor" };
        var board = new Equipment { Name = "interaktív tábla" };
        var sound = new Equipment { Name = "hangosítás" };
        var computers = new Equipment { Name = "tanulói számítógépek" };
        var headphones = new Equipment { Name = "fejhallgatók" };
        var piano = new Equipment { Name = "zongora" };

        var hall = new Room { Name = "Díszterem", Floor = 0, Capacity = 120,
            Equipment = [projector, sound, piano] };
        var library = new Room { Name = "Könyvtár", Floor = 0, Capacity = 40,
            Equipment = [projector] };
        var gym = new Room { Name = "Tornaterem", Floor = 0, Capacity = 60,
            Equipment = [sound] };
        var it1 = new Room { Name = "Informatika 1", Floor = 1, Capacity = 16,
            Equipment = [projector, computers] };
        var it2 = new Room { Name = "Informatika 2", Floor = 1, Capacity = 16,
            Equipment = [projector, board, computers] };
        var lab = new Room { Name = "Nyelvi labor", Floor = 1, Capacity = 20,
            Equipment = [board, headphones, computers] };
        var r101 = new Room { Name = "101", Floor = 1, Capacity = 32,
            Equipment = [projector] };
        var r102 = new Room { Name = "102", Floor = 1, Capacity = 32,
            Equipment = [board] };
        var r201 = new Room { Name = "201", Floor = 2, Capacity = 30,
            Equipment = [projector, board] };
        var r202 = new Room { Name = "202", Floor = 2, Capacity = 30 };
        context.Rooms.AddRange(hall, library, gym, it1, it2, lab,
            r101, r102, r201, r202);

        context.SchoolClasses.AddRange(
            new SchoolClass { Name = "9.A", Homeroom = r101 },
            new SchoolClass { Name = "9.B", Homeroom = r102 },
            new SchoolClass { Name = "10.A", Homeroom = r201 },
            new SchoolClass { Name = "10.B", Homeroom = r202 },
            new SchoolClass { Name = "11.A", Homeroom = lab },
            new SchoolClass { Name = "11.B" },
            new SchoolClass { Name = "12.A" });

        context.Bookings.AddRange(
            Book(hall, "2027-03-15", "08:00", "09:30", "Szalagavató főpróba", "Szűts Anna"),
            Book(it1, "2027-03-15", "10:00", "11:30", "Webfejlesztés szakkör", "Kelemen Gábor"),
            Book(library, "2027-03-15", "14:00", "16:00", "Olvasóklub", "Bakos Irén"),
            Book(it2, "2027-03-16", "08:00", "12:00", "Próbavizsga (12.A)", "Kelemen Gábor"),
            Book(lab, "2027-03-16", "13:00", "14:30", "Angol szóbeli gyakorlás", "Rácz Judit"),
            Book(hall, "2027-03-16", "13:00", "15:00", "Iskolai kórus", "Pintér Ádám"),
            Book(it1, "2027-03-17", "08:00", "09:30", "Robotika bemutató", "Kelemen Gábor"),
            Book(hall, "2027-03-17", "14:00", "16:00", "Tantestületi értekezlet", "Szűts Anna"),
            Book(gym, "2027-03-18", "10:00", "12:00", "Kosárlabda-bajnokság", "Pintér Ádám"),
            Book(hall, "2027-03-19", "08:00", "13:00", "Nyílt nap", "Szűts Anna"));

        context.SaveChanges();
    }

    private static Booking Book(Room room, string date, string start, string end,
        string title, string bookedBy) => new()
    {
        Room = room,
        Date = DateOnly.Parse(date),
        StartTime = TimeOnly.Parse(start),
        EndTime = TimeOnly.Parse(end),
        Title = title,
        BookedBy = bookedBy
    };
}
