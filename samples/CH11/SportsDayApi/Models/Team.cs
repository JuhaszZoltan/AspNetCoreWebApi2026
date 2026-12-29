using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SportsDayApi.Models;

// 11.2: az adatbázisból generált osztály.
public partial class Team
{
    [Key]
    public int Id { get; set; }

    [StringLength(10)]
    public string ClassName { get; set; } = null!;

    [InverseProperty("Team")]
    public virtual ICollection<Result> Results { get; set; } = new List<Result>();
}
