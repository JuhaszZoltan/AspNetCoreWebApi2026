using Microsoft.AspNetCore.Identity;
using RoomBookingApi.Models;

namespace RoomBookingApi.Data;

// A kezdőadatok: az Update-Database futtatja, ha az adatbázis még üres.
public static class SeedData
{
    public static void Fill(ApplicationDbContext context)
    {
        if (!context.Users.Any())
        {
            AppUser admin = new() { UserName = "admin", Role = "admin" };
            admin.PasswordHash = new PasswordHasher<AppUser>()
                .HashPassword(admin, "Admin123!");
            context.Users.Add(admin);
            // A foglalások a termekkel együtt mentődnek, a kulcsokat az EF Core tölti ki.
            context.SaveChanges();
        }

        // Minden Update-Database lefuttatja, ezért meglévő adatnál azonnal kilép.
        if (context.Rooms.Any())
        {
            return;
        }

        Equipment projector = new() { Name = "projektor" };
        Equipment board = new() { Name = "interaktív tábla" };
        Equipment sound = new() { Name = "hangosítás" };
        Equipment computers = new() { Name = "tanulói számítógépek" };
        Equipment headphones = new() { Name = "fejhallgatók" };
        Equipment piano = new() { Name = "zongora" };

        Room hall = new() { Name = "Díszterem", Floor = 0, Capacity = 120,
            Equipment = [projector, sound, piano] };
        Room library = new() { Name = "Könyvtár", Floor = 0, Capacity = 40,
            Equipment = [projector] };
        Room gym = new() { Name = "Tornaterem", Floor = 0, Capacity = 60,
            Equipment = [sound] };
        Room it1 = new() { Name = "Informatika 1", Floor = 1, Capacity = 16,
            Equipment = [projector, computers] };
        Room it2 = new() { Name = "Informatika 2", Floor = 1, Capacity = 16,
            Equipment = [projector, board, computers] };
        Room lab = new() { Name = "Nyelvi labor", Floor = 1, Capacity = 20,
            Equipment = [board, headphones, computers] };
        Room r101 = new() { Name = "101", Floor = 1, Capacity = 32,
            Equipment = [projector] };
        Room r102 = new() { Name = "102", Floor = 1, Capacity = 32,
            Equipment = [board] };
        Room r201 = new() { Name = "201", Floor = 2, Capacity = 30,
            Equipment = [projector, board] };
        Room r202 = new() { Name = "202", Floor = 2, Capacity = 30 };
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
