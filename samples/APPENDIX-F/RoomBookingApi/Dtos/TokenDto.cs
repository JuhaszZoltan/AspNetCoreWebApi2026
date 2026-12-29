namespace RoomBookingApi.Dtos;

// D.4: a bejelentkezés válasza.
// A sikeres bejelentkezés válasza.
public class TokenDto
{
    public string Token { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public string UserName { get; set; } = "";
    public string Role { get; set; } = "";
}
