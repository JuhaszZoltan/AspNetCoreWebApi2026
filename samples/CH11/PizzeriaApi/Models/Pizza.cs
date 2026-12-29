using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PizzeriaApi.Models;

// 11.2: az adatbázisból generált osztály.
public partial class Pizza
{
    [Key]
    public int Id { get; set; }

    [StringLength(40)]
    public string Name { get; set; } = null!;

    public int Price { get; set; }

    public bool IsVegetarian { get; set; }

    [InverseProperty("Pizza")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
