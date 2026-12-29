using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzeriaApi.Data;
using PizzeriaApi.Dtos;
using PizzeriaApi.Models;

namespace PizzeriaApi.Controllers;

// „B” feladatsor: a pizzák listája (1 pont), a szűrés (1), a három legnépszerűbb (2).
[Route("api/[controller]")]
[ApiController]
public class PizzasController(ApplicationDbContext context) : ControllerBase
{
    // GET: api/pizzas?vegetarian=true
    [HttpGet]
    public async Task<ActionResult<List<PizzaDto>>> GetPizzas(bool? vegetarian)
    {
        IQueryable<Pizza> pizzas = context.Pizzas;
        if (vegetarian is not null)
        {
            pizzas = pizzas.Where(p => p.IsVegetarian == vegetarian);
        }
        return await pizzas
            .OrderBy(p => p.Price).ThenBy(p => p.Name)
            .Select(p => new PizzaDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                IsVegetarian = p.IsVegetarian
            })
            .ToListAsync();
    }

    // GET: api/pizzas/top
    [HttpGet("top")]
    public async Task<ActionResult<List<TopPizzaDto>>> GetTopPizzas()
    {
        return await context.OrderItems
            // A tételekből indulunk; a soha nem rendelt pizza így kimarad.
            .GroupBy(i => i.Pizza.Name)
            .Select(g => new TopPizzaDto
            {
                Name = g.Key,
                Quantity = g.Sum(i => i.Quantity)
            })
            // A holtversenyt is el kell dönteni, különben a sorrend véletlenszerű.
            .OrderByDescending(p => p.Quantity).ThenBy(p => p.Name)
            .Take(3)
            .ToListAsync();
    }
}
