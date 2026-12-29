namespace LibraryApi.Dtos;

// 5.3: a kölcsönzés a könyv címével és a tag nevével, hogy a kliensnek ne kelljen újabb kérés.
public class LoanDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = "";
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public DateOnly LoanDate { get; set; }
    public DateOnly DueDate { get; set; }
    public DateOnly? ReturnDate { get; set; }
    // Számolt mező, a táblában nincs ilyen oszlop.
    public bool IsOverdue { get; set; }
}
