namespace RoomBookingApi.Dtos;

// 6.2 és 6.4: a terem, ahogy a kliens látja: a kapcsolt adatokból csak a nevek.
public class RoomDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public string? HomeroomClass { get; set; }
    public List<string> Equipment { get; set; } = [];
}
