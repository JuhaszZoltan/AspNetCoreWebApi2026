namespace LibraryApi.Dtos;

// 4.5: egy szerző könyveinek száma.
public class AuthorStatsDto
{
    public string Author { get; set; } = "";
    public int BookCount { get; set; }
}
