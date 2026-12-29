namespace LibraryApi.Dtos;

// Ezt adja vissza az API.
public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int AuthorId { get; set; }
    public string Author { get; set; } = "";
    public int PublishedYear { get; set; }
    public string Genre { get; set; } = "";
    public int Pages { get; set; }
    public int Copies { get; set; }
    public bool IsCompulsory { get; set; }
    // 3.6: új oszlop a táblában; a válaszba csak azért került be, mert itt felvettük.
    public string? ShelfCode { get; set; }
}
