namespace FirstApi.Models;

// 1.3: egy nap menüje. A JSON mezőnevei ezekből a tulajdonságokból lesznek, kis kezdőbetűvel.
public class Lunch
{
    public int Day { get; set; }
    public string DayName { get; set; } = "";
    public string Soup { get; set; } = "";
    public string MainCourse { get; set; } = "";
    public int Price { get; set; }
}
