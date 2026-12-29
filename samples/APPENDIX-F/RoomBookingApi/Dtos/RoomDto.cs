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

    // Az 1-es verzió csak egy régi alak: ugyanaz az adat, átcsomagolva.
    public static RoomDto From(RoomV2Dto room) => new()
    {
        Id = room.Id,
        Name = room.Name,
        Floor = room.Floor,
        Capacity = room.Capacity,
        HomeroomClass = room.HomeroomClass,
        Equipment = room.Equipment.Select(e => e.Name).ToList()
    };
}
