namespace LibraryApi.Dtos;

// 4.5: egy műfaj összesítése.
public class GenreStatsDto
{
    public string Genre { get; set; } = "";
    public int BookCount { get; set; }
    public int TotalCopies { get; set; }
    public double AveragePages { get; set; }
}
