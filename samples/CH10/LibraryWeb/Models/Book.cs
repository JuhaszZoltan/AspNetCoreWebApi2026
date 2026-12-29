using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LibraryWeb.Models;

// 3.2: az adatbázisból generált osztály.
public partial class Book
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Title { get; set; } = null!;

    public int AuthorId { get; set; }

    public int PublishedYear { get; set; }

    [StringLength(30)]
    public string Genre { get; set; } = null!;

    public int Pages { get; set; }

    public int Copies { get; set; }

    public bool IsCompulsory { get; set; }

    [StringLength(10)]
    public string? ShelfCode { get; set; }

    public int? PurchasePrice { get; set; }

    [ForeignKey("AuthorId")]
    [InverseProperty("Books")]
    public virtual Author Author { get; set; } = null!;

    [InverseProperty("Book")]
    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
