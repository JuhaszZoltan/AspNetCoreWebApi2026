using System.Text.Json.Serialization;

namespace RoomBookingApi.Dtos;

// 6.5: foglalás a terem nevével.
public class BookingDto
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string RoomName { get; set; } = "";
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string Title { get; set; } = "";
    public string BookedBy { get; set; } = "";

    // Nem a törzsben megy ki, hanem az ETag fejlécben.
    [JsonIgnore]
    public byte[] RowVersion { get; set; } = [];
}
