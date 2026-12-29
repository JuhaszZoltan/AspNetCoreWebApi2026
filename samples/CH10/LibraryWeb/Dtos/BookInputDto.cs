using System.ComponentModel.DataAnnotations;

namespace LibraryWeb.Dtos;

// Az új könyv és a módosítás űrlapja (a 10.6-tól az API is ezt fogadja).
public class BookInputDto
{
    [Display(Name = "Cím")]
    [Required(ErrorMessage = "A cím megadása kötelező.")]
    [StringLength(100, ErrorMessage = "A cím legfeljebb 100 karakter.")]
    public string Title { get; set; } = "";

    [Display(Name = "Szerző")]
    [Required(ErrorMessage = "A szerző megadása kötelező.")]
    public int? AuthorId { get; set; }

    [Display(Name = "Kiadás éve")]
    [Required(ErrorMessage = "A kiadás évének megadása kötelező.")]
    [Range(1450, 2030, ErrorMessage = "A kiadás éve 1450 és 2030 között lehet.")]
    public int? PublishedYear { get; set; }

    [Display(Name = "Műfaj")]
    [Required(ErrorMessage = "A műfaj megadása kötelező.")]
    [StringLength(30, ErrorMessage = "A műfaj legfeljebb 30 karakter.")]
    public string Genre { get; set; } = "";

    [Display(Name = "Oldalszám")]
    [Required(ErrorMessage = "Az oldalszám megadása kötelező.")]
    [Range(1, 5000, ErrorMessage = "Az oldalszám 1 és 5000 között lehet.")]
    public int? Pages { get; set; }

    [Display(Name = "Példányszám")]
    [Required(ErrorMessage = "A példányszám megadása kötelező.")]
    [Range(0, 100, ErrorMessage = "A példányszám 0 és 100 között lehet.")]
    public int? Copies { get; set; }

    [Display(Name = "Kötelező olvasmány")]
    public bool IsCompulsory { get; set; }

    [Display(Name = "Polcjelzet")]
    [StringLength(10, ErrorMessage = "A polcjelzet legfeljebb 10 karakter.")]
    public string? ShelfCode { get; set; }
}
