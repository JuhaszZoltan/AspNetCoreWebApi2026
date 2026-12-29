using System.ComponentModel.DataAnnotations;

namespace RoomBookingApi.Models;

// Egy bejelentkezés egy eszközön. A tokennek csak a hash-e van itt.
public class LoginSession
{
    public Guid Id { get; set; }

    public int UserId { get; set; }

    public AppUser User { get; set; } = null!;

    [StringLength(64)]
    public string SecretHash { get; set; } = "";

    public DateTime ExpiresAt { get; set; }
}
