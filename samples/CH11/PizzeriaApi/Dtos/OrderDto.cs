namespace PizzeriaApi.Dtos;

// „B” feladatsor: a rendelés a tételeivel; a LineTotal és a Total számolt mező.
public class OrderDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = "";
    public string Address { get; set; } = "";
    public DateTime OrderedAt { get; set; }
    public bool IsDelivered { get; set; }
    public List<OrderItemDto> Items { get; set; } = [];
    public int Total { get; set; }
}

public class OrderItemDto
{
    public string Pizza { get; set; } = "";
    public int Quantity { get; set; }
    public int UnitPrice { get; set; }
    public int LineTotal { get; set; }
}
