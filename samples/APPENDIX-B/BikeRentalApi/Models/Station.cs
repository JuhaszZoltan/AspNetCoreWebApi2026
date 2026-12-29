using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BikeRentalApi.Models;

// 11.2: az adatbázisból generált osztály; a Bikes az állomás kerékpárjai.
[Table("stations")]
public partial class Station
{
    [Key]
    [Column(TypeName = "int(11)")]
    public int Id { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [StringLength(30)]
    public string District { get; set; } = null!;

    [InverseProperty("Station")]
    public virtual ICollection<Bike> Bikes { get; set; } = new List<Bike>();
}
