namespace BikeRentalApi.Dtos;

// „A” feladatsor: a mezőnevek a mintaválaszból, az állomásnak csak a neve.
public class BikeDto
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string BikeType { get; set; } = "";
    public string Station { get; set; } = "";
    public int HourlyPrice { get; set; }
    public bool IsAvailable { get; set; }
}
