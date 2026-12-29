using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RoomBookingApi.Models;

// 6.1–6.3: terem. A név egyediségét index biztosítja, az adatbázisban is.
[Index(nameof(Name), IsUnique = true)]
public class Room
{
    public int Id { get; set; }

    [StringLength(30)]
    public string Name { get; set; } = "";

    public int Floor { get; set; }

    public int Capacity { get; set; }

    // Egy teremhez több foglalás (1:N).
    public List<Booking> Bookings { get; set; } = [];

    // Mindkét oldalon lista (N:M): a kapcsolótáblát az EF Core hozza létre.
    public List<Equipment> Equipment { get; set; } = [];

    [StringLength(40)]
    public string? PhotoName { get; set; }

    // Legfeljebb egy osztály terme (1:1).
    public SchoolClass? HomeroomClass { get; set; }
}
