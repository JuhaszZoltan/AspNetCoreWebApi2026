namespace LibraryApi.Dtos;

// 4.4: a könyvtár összesítő számai.
public class LibraryStatsDto
{
    public int BookCount { get; set; }
    public int TotalCopies { get; set; }
    public int CompulsoryCount { get; set; }
    public double AveragePages { get; set; }
    public int OldestYear { get; set; }
    public int NewestYear { get; set; }
}
