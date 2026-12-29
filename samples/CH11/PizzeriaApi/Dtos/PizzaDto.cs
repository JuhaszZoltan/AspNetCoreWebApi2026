namespace PizzeriaApi.Dtos;

// „B” feladatsor: a pizza és a toplista egy sora.
public class PizzaDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Price { get; set; }
    public bool IsVegetarian { get; set; }
}

public class TopPizzaDto
{
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
}
