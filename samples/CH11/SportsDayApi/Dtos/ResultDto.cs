using System.ComponentModel.DataAnnotations;

namespace SportsDayApi.Dtos;

// „C” feladatsor: az eredmény válasza és kérése.
public class ResultDto
{
    public int Id { get; set; }
    public string Event { get; set; } = "";
    public string StudentName { get; set; } = "";
    public string ClassName { get; set; } = "";
    public decimal Score { get; set; }
    public string Unit { get; set; } = "";
}

public class ResultInputDto
{
    [Required(ErrorMessage = "A versenyszám megadása kötelező.")]
    public int? EventId { get; set; }

    [Required(ErrorMessage = "Az osztály megadása kötelező.")]
    public int? TeamId { get; set; }

    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(60, ErrorMessage = "A név legfeljebb 60 karakter.")]
    public string StudentName { get; set; } = "";

    [Required(ErrorMessage = "Az eredmény megadása kötelező.")]
    [Range(0.01, 9999.99, ErrorMessage = "Az eredmény 0,01 és 9999,99 között lehet.")]
    // A decimal pontosan tárolja a két tizedest, a double nem.
    public decimal? Score { get; set; }
}
