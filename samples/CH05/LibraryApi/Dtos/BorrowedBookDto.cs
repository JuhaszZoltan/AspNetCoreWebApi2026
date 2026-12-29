namespace LibraryApi.Dtos;

// 5.3: a legtöbbet kölcsönzött könyvek listájának egy sora.
public class BorrowedBookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int LoanCount { get; set; }
}
