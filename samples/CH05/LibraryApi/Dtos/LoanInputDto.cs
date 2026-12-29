using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Dtos;

// 5.4: a kliens csak ezt a kettőt küldi, a dátumokat a szerver írja be.
public class LoanInputDto
{
    [Required(ErrorMessage = "A könyv azonosítójának megadása kötelező.")]
    public int? BookId { get; set; }

    [Required(ErrorMessage = "A tag azonosítójának megadása kötelező.")]
    public int? MemberId { get; set; }
}
