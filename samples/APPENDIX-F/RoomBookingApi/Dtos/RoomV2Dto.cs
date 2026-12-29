namespace RoomBookingApi.Dtos;

// F.3: a 2. verzió alakja; a régi RoomDto ebből készül, nem fordítva.
// A 2-es verzió: a felszerelésnek azonosítója is van.
public class RoomV2Dto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public string? HomeroomClass { get; set; }
    public bool HasPhoto { get; set; }
    public List<RoomEquipmentDto> Equipment { get; set; } = [];
}

public class RoomEquipmentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
