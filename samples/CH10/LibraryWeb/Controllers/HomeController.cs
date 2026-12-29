using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LibraryWeb.Models;

namespace LibraryWeb.Controllers;

// 10.1: a kezdőlap; a nézet a View(hours) hívásból kapja a listát.
public class HomeController : Controller
{
    public IActionResult Index()
    {
        List<OpeningHours> hours =
        [
            new OpeningHours { Day = "hétfő", Hours = "7:30–16:00" },
            new OpeningHours { Day = "kedd", Hours = "7:30–16:00" },
            new OpeningHours { Day = "szerda", Hours = "7:30–14:00" },
            new OpeningHours { Day = "csütörtök", Hours = "7:30–16:00" },
            new OpeningHours { Day = "péntek", Hours = "7:30–13:00" },
            new OpeningHours { Day = "szombat–vasárnap", Hours = "zárva" }
        ];
        return View(hours);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
