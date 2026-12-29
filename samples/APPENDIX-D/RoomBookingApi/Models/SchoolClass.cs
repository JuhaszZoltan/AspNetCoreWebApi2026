using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RoomBookingApi.Models;

// 6.3: osztály; a HomeroomId lehet null, mert nem mindegyiknek van saját terme.
[Index(nameof(Name), IsUnique = true)]
public class SchoolClass
{
    public int Id { get; set; }

    [StringLength(10)]
    public string Name { get; set; } = "";

    public int? HomeroomId { get; set; }

    public Room? Homeroom { get; set; }
}
