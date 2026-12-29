using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Dtos;

// Ezt fogadja az API új könyv felvételekor (POST) és módosításkor (PUT).
public class BookInputDto
{
    [Required(ErrorMessage = "A cím megadása kötelező.")]
    [StringLength(100, ErrorMessage = "A cím legfeljebb 100 karakter.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "A szerző megadása kötelező.")]
    [StringLength(60, ErrorMessage = "A szerző neve legfeljebb 60 karakter.")]
    public string Author { get; set; } = "";

    [Required(ErrorMessage = "A kiadás évének megadása kötelező.")]
    [Range(1450, 2030, ErrorMessage = "A kiadás éve 1450 és 2030 között lehet.")]
    // Az int? miatt látszik a hiányzó mező; a sima int 0 lenne, és más hibaüzenetet adna.
    public int? PublishedYear { get; set; }

    [Required(ErrorMessage = "A műfaj megadása kötelező.")]
    [StringLength(30, ErrorMessage = "A műfaj legfeljebb 30 karakter.")]
    public string Genre { get; set; } = "";

    [Required(ErrorMessage = "Az oldalszám megadása kötelező.")]
    [Range(1, 5000, ErrorMessage = "Az oldalszám 1 és 5000 között lehet.")]
    public int? Pages { get; set; }

    [Range(0, 100, ErrorMessage = "A példányszám 0 és 100 között lehet.")]
    public int Copies { get; set; }

    public bool IsCompulsory { get; set; }

    [StringLength(10, ErrorMessage = "A polc jelzete legfeljebb 10 karakter.")]
    public string? ShelfCode { get; set; }
}
