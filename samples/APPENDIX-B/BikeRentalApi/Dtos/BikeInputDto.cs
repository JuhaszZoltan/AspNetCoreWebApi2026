using System.ComponentModel.DataAnnotations;

namespace BikeRentalApi.Dtos;

// „A” feladatsor: a POST szabályai a feladat szövegének üzeneteivel.
public class BikeInputDto
{
    [Required(ErrorMessage = "A kód megadása kötelező.")]
    [StringLength(10, ErrorMessage = "A kód legfeljebb 10 karakter.")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "A típus megadása kötelező.")]
    [AllowedValues("városi", "trekking", "elektromos",
        ErrorMessage = "A típus városi, trekking vagy elektromos lehet.")]
    public string BikeType { get; set; } = "";

    [Required(ErrorMessage = "Az állomás megadása kötelező.")]
    public int? StationId { get; set; }

    [Required(ErrorMessage = "Az óradíj megadása kötelező.")]
    [Range(100, 5000, ErrorMessage = "Az óradíj 100 és 5000 Ft között lehet.")]
    public int? HourlyPrice { get; set; }
}
