namespace SportsDayApi.Dtos;

// „C” feladatsor: a versenyszám és a rangsor egy sora.
public class EventDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    public bool HigherIsBetter { get; set; }
    public int ResultCount { get; set; }
}

public class RankingDto
{
    public int Place { get; set; }
    public string StudentName { get; set; } = "";
    public string ClassName { get; set; } = "";
    public decimal Score { get; set; }
}
