using System.ComponentModel.DataAnnotations;

namespace RoomBookingApi.Dtos;

// 6.2: új terem adatai.
public class RoomInputDto
{
    [Required(ErrorMessage = "A terem nevének megadása kötelező.")]
    [StringLength(30, ErrorMessage = "A terem neve legfeljebb 30 karakter.")]
    public string Name { get; set; } = "";

    [Range(-1, 4, ErrorMessage = "Az emelet -1 és 4 között lehet.")]
    public int Floor { get; set; }

    [Required(ErrorMessage = "A férőhelyek számának megadása kötelező.")]
    [Range(1, 500, ErrorMessage = "A férőhelyek száma 1 és 500 között lehet.")]
    public int? Capacity { get; set; }
}
