using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PizzeriaApi.Models;

// 11.2: az adatbázisból generált osztály: egy pizza egy rendelésben, darabszámmal.
public partial class OrderItem
{
    [Key]
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int PizzaId { get; set; }

    public int Quantity { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("OrderItems")]
    public virtual Order Order { get; set; } = null!;

    [ForeignKey("PizzaId")]
    [InverseProperty("OrderItems")]
    public virtual Pizza Pizza { get; set; } = null!;
}
