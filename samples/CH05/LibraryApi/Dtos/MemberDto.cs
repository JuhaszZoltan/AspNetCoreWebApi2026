namespace LibraryApi.Dtos;

// 5.3: a tag a nála lévő könyvek számával.
public class MemberDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string ClassName { get; set; } = "";
    public string Email { get; set; } = "";
    public int ActiveLoanCount { get; set; }
}
