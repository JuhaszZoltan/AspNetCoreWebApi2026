using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SportsDayApi.Models;

// 11.2: az adatbázisból generált osztály.
public partial class Result
{
    [Key]
    public int Id { get; set; }

    public int EventId { get; set; }

    public int TeamId { get; set; }

    [StringLength(60)]
    public string StudentName { get; set; } = null!;

    [Column(TypeName = "decimal(6, 2)")]
    public decimal Score { get; set; }

    [ForeignKey("EventId")]
    [InverseProperty("Results")]
    public virtual Event Event { get; set; } = null!;

    [ForeignKey("TeamId")]
    [InverseProperty("Results")]
    public virtual Team Team { get; set; } = null!;
}
