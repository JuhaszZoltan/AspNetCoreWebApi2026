using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LibraryWeb.Models;

// 3.2: az adatbázisból generált osztály.
public partial class Loan
{
    [Key]
    public int Id { get; set; }

    public int BookId { get; set; }

    public int MemberId { get; set; }

    public DateOnly LoanDate { get; set; }

    public DateOnly DueDate { get; set; }

    public DateOnly? ReturnDate { get; set; }

    [ForeignKey("BookId")]
    [InverseProperty("Loans")]
    public virtual Book Book { get; set; } = null!;

    [ForeignKey("MemberId")]
    [InverseProperty("Loans")]
    public virtual Member Member { get; set; } = null!;
}
