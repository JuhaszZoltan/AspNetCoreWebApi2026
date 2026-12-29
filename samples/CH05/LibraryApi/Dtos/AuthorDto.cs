namespace LibraryApi.Dtos;

// 5.2: a szerző a könyvei számával; a könyvek külön végponton kérhetők le.
public class AuthorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int? BirthYear { get; set; }
    public string? Nationality { get; set; }
    public int BookCount { get; set; }
}
