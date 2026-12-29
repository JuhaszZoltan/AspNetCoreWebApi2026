using System.ComponentModel.DataAnnotations;

namespace RoomBookingApi.Models;

// 6.1: foglalás. A RoomId a külső kulcs, a Room a hozzá tartozó terem.
public class Booking
{
    public int Id { get; set; }

    public int RoomId { get; set; }

    public Room Room { get; set; } = null!;

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    [StringLength(100)]
    public string Title { get; set; } = "";

    [StringLength(60)]
    public string BookedBy { get; set; } = "";

    // Az SQL Server minden módosításkor új értéket ad neki.
    [Timestamp]
    public byte[] RowVersion { get; set; } = [];
}
