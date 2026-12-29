using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Dtos;

// 5.2: új szerző adatai.
public class AuthorInputDto
{
    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(60, ErrorMessage = "A név legfeljebb 60 karakter.")]
    public string Name { get; set; } = "";

    [Range(1000, 2020, ErrorMessage = "A születési év 1000 és 2020 között lehet.")]
    public int? BirthYear { get; set; }

    [StringLength(30, ErrorMessage = "A nemzetiség legfeljebb 30 karakter.")]
    public string? Nationality { get; set; }
}
