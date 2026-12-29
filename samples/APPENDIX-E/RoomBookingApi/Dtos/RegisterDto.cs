using System.ComponentModel.DataAnnotations;

namespace RoomBookingApi.Dtos;

// D.4: a regisztráció adatai; szerepkört nem fogad, mert azt a kliens nem választhatja.
// Regisztrációkor ezt küldi a kliens.
public class RegisterDto
{
    [Required(ErrorMessage = "A felhasználónév megadása kötelező.")]
    [StringLength(30, MinimumLength = 3,
        ErrorMessage = "A felhasználónév 3–30 karakter.")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "A jelszó megadása kötelező.")]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "A jelszó legalább 8 karakter.")]
    public string Password { get; set; } = "";
}
