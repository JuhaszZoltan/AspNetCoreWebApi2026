using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SportsDayApi.Models;

// 11.2: az adatbázisból generált osztály.
public partial class Event
{
    [Key]
    public int Id { get; set; }

    [StringLength(40)]
    public string Name { get; set; } = null!;

    [StringLength(5)]
    public string Unit { get; set; } = null!;

    public bool HigherIsBetter { get; set; }

    [InverseProperty("Event")]
    public virtual ICollection<Result> Results { get; set; } = new List<Result>();
}
