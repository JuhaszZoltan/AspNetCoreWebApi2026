namespace LibraryWeb.Dtos;

// Egy könyv adatai a nézeteknek (és a 10.6-tól az API-nak).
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
    public string? ShelfCode { get; set; }
}
