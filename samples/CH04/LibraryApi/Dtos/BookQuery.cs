using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Dtos;

// A könyvlista szűrő-, rendező- és lapozóparaméterei (a query stringből).
public class BookQuery
{
    public string? Genre { get; set; }

    public int? FromYear { get; set; }

    public int? ToYear { get; set; }

    public bool? Compulsory { get; set; }

    [AllowedValues("title", "author", "year", "pages", ErrorMessage =
        "A rendezés lehetséges értékei: title, author, year, pages.")]
    public string Sort { get; set; } = "title";

    public bool Desc { get; set; }

    [Range(1, 1000, ErrorMessage = "Az oldalszám 1 és 1000 között lehet.")]
    public int? Page { get; set; }

    [Range(1, 50, ErrorMessage = "Az oldalméret 1 és 50 között lehet.")]
    public int PageSize { get; set; } = 10;
}
