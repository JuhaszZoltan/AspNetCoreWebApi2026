using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RoomBookingApi.Models;

// D.2: felhasználó. A jelszónak csak a hash-e kerül az adatbázisba.
// Nem User a neve: a ControllerBase-nek már van User tulajdonsága.
[Index(nameof(UserName), IsUnique = true)]
public class AppUser
{
    public int Id { get; set; }

    [StringLength(30)]
    public string UserName { get; set; } = "";

    [StringLength(200)]
    public string PasswordHash { get; set; } = "";

    [StringLength(10)]
    public string Role { get; set; } = "user";
}
