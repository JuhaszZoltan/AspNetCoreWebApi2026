using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Models;

// 3.2: a Books tábla egy sora, generált osztály. A beszerzési ár is benne van: ezért nem ezt
// adjuk a kliensnek.
public partial class Book
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Title { get; set; } = null!;

    [StringLength(60)]
    public string Author { get; set; } = null!;

    public int PublishedYear { get; set; }

    [StringLength(30)]
    public string Genre { get; set; } = null!;

    public int Pages { get; set; }

    public int Copies { get; set; }

    public bool IsCompulsory { get; set; }

    [StringLength(10)]
    public string? ShelfCode { get; set; }

    public int? PurchasePrice { get; set; }
}
