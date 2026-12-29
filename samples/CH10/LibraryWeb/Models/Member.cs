using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LibraryWeb.Models;

// 3.2: az adatbázisból generált osztály.
[Index("Email", Name = "UQ_Members_Email", IsUnique = true)]
public partial class Member
{
    [Key]
    public int Id { get; set; }

    [StringLength(60)]
    public string Name { get; set; } = null!;

    [StringLength(10)]
    public string ClassName { get; set; } = null!;

    [StringLength(100)]
    public string Email { get; set; } = null!;

    [InverseProperty("Member")]
    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
