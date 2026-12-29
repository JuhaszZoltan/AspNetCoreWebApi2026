namespace FirstApi.Models;

// 1.6: a kalkulátor válasza; a bemenetet is visszaadja, így a kliens látja, mire szól az ár.
public class TicketPrice
{
    public int Age { get; set; }
    public int Weekday { get; set; }
    public bool Is3D { get; set; }
    public int BasePrice { get; set; }
    public int DiscountPercent { get; set; }
    public int FinalPrice { get; set; }
}
