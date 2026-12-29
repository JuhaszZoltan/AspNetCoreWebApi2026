using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Models;

// 5.1: a második adatbázisból generált osztály; a Books gyűjtemény a kapcsolat túloldala.
public partial class Author
{
    [Key]
    public int Id { get; set; }

    [StringLength(60)]
    public string Name { get; set; } = null!;

    public int? BirthYear { get; set; }

    [StringLength(30)]
    public string? Nationality { get; set; }

    [InverseProperty("Author")]
    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
