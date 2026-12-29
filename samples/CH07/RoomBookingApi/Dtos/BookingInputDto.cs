using System.ComponentModel.DataAnnotations;

namespace RoomBookingApi.Dtos;

// 6.5: a foglalás kérése. A mezők nullázhatók, így a hiányzó érték 400-at ad, nem éjfélt.
public class BookingInputDto
{
    [Required(ErrorMessage = "A terem azonosítójának megadása kötelező.")]
    public int? RoomId { get; set; }

    [Required(ErrorMessage = "A dátum megadása kötelező.")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "A kezdés időpontjának megadása kötelező.")]
    public TimeOnly? StartTime { get; set; }

    [Required(ErrorMessage = "A befejezés időpontjának megadása kötelező.")]
    public TimeOnly? EndTime { get; set; }

    [Required(ErrorMessage = "A cím megadása kötelező.")]
    [StringLength(100, ErrorMessage = "A cím legfeljebb 100 karakter.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "A foglaló nevének megadása kötelező.")]
    [StringLength(60, ErrorMessage = "A foglaló neve legfeljebb 60 karakter.")]
    public string BookedBy { get; set; } = "";
}
