using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PizzeriaApi.Models;

// 11.2: az adatbázisból generált osztály; az OrderItems a rendelés tételei.
public partial class Order
{
    [Key]
    public int Id { get; set; }

    [StringLength(60)]
    public string CustomerName { get; set; } = null!;

    [StringLength(100)]
    public string Address { get; set; } = null!;

    [Precision(0)]
    public DateTime OrderedAt { get; set; }

    public bool IsDelivered { get; set; }

    [InverseProperty("Order")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
