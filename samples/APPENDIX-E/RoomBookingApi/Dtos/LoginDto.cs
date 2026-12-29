using System.ComponentModel.DataAnnotations;

namespace RoomBookingApi.Dtos;

// D.4: a bejelentkezés adatai.
// Bejelentkezéskor ezt küldi a kliens.
public class LoginDto
{
    [Required(ErrorMessage = "A felhasználónév megadása kötelező.")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "A jelszó megadása kötelező.")]
    public string Password { get; set; } = "";
}
