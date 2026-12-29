namespace BikeRentalApi.Dtos;

// „A” feladatsor: az összesítés egy sora.
public class StationSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string District { get; set; } = "";
    public int BikeCount { get; set; }
    public int AvailableCount { get; set; }
}
