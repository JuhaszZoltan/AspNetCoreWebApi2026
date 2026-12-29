using System.ComponentModel.DataAnnotations;

namespace PizzeriaApi.Dtos;

// „B” feladatsor: a rendelés felvétele. A tételek szabályait is ellenőrzi a keretrendszer.
public class OrderInputDto
{
    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(60, ErrorMessage = "A név legfeljebb 60 karakter.")]
    public string CustomerName { get; set; } = "";

    [Required(ErrorMessage = "A cím megadása kötelező.")]
    [StringLength(100, ErrorMessage = "A cím legfeljebb 100 karakter.")]
    public string Address { get; set; } = "";

    [Required(ErrorMessage = "A tételek megadása kötelező.")]
    [MinLength(1, ErrorMessage = "Legalább egy pizzát rendelni kell.")]
    public List<OrderItemInputDto> Items { get; set; } = [];
}

public class OrderItemInputDto
{
    [Required(ErrorMessage = "A pizza megadása kötelező.")]
    public int? PizzaId { get; set; }

    [Required(ErrorMessage = "A darabszám megadása kötelező.")]
    [Range(1, 10, ErrorMessage = "A darabszám 1 és 10 között lehet.")]
    public int? Quantity { get; set; }
}
