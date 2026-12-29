using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BikeRentalApi.Models;

// 11.2: az adatbázisból generált osztály; a Station a kerékpár állomása.
[Table("bikes")]
[Index("StationId", Name = "FK_Bikes_Stations")]
[Index("Code", Name = "UQ_Bikes_Code", IsUnique = true)]
public partial class Bike
{
    [Key]
    [Column(TypeName = "int(11)")]
    public int Id { get; set; }

    [StringLength(10)]
    public string Code { get; set; } = null!;

    [StringLength(20)]
    public string BikeType { get; set; } = null!;

    [Column(TypeName = "int(11)")]
    public int StationId { get; set; }

    [Column(TypeName = "int(11)")]
    public int HourlyPrice { get; set; }

    public bool IsAvailable { get; set; }

    [ForeignKey("StationId")]
    [InverseProperty("Bikes")]
    public virtual Station Station { get; set; } = null!;
}
