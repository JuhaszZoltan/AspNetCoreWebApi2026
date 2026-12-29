using System.ComponentModel.DataAnnotations;

namespace ConcertsApi.Models;

// 2.1 és 2.3: a koncert és a szabályai. Hibás adatnál az [ApiController] a metódus futása előtt
// 400-zal válaszol.
public class Concert
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Az előadó megadása kötelező.")]
    [StringLength(60, ErrorMessage = "Az előadó neve legfeljebb 60 karakter.")]
    public string Performer { get; set; } = "";

    [Required(ErrorMessage = "A helyszín megadása kötelező.")]
    [StringLength(60, ErrorMessage = "A helyszín neve legfeljebb 60 karakter.")]
    public string Venue { get; set; } = "";

    public DateOnly Date { get; set; }

    [Range(0, 50000, ErrorMessage = "A jegyár 0 és 50 000 Ft között lehet.")]
    public int TicketPrice { get; set; }

    public bool IsSoldOut { get; set; }
}
