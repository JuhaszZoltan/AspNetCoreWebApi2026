namespace RoomBookingApi.Dtos;

// 6.4: felszerelés, és hogy hány teremben van.
public class EquipmentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int RoomCount { get; set; }
}
