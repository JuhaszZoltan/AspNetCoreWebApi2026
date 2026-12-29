using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RoomBookingApi.Models;

// 6.3: felszerelés; egy fajta több teremben is lehet.
[Index(nameof(Name), IsUnique = true)]
public class Equipment
{
    public int Id { get; set; }

    [StringLength(40)]
    public string Name { get; set; } = "";

    public List<Room> Rooms { get; set; } = [];
}
