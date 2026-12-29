using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzeriaApi.Data;
using PizzeriaApi.Dtos;
using PizzeriaApi.Models;

namespace PizzeriaApi.Controllers;

// „B” feladatsor: egy rendelés (2 + 1 pont), felvétel (2 + 2), lemondás (2).
[Route("api/[controller]")]
[ApiController]
public class OrdersController(ApplicationDbContext context) : ControllerBase
{
    // GET: api/orders/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        Order? order = await context.Orders
            // Két szint mélyen: a tételek és a tételek pizzái.
            .Include(o => o.OrderItems).ThenInclude(i => i.Pizza)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order is null)
        {
            return NotFound();
        }
        return ToDto(order);
    }

    // POST: api/orders
    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateOrder(OrderInputDto input)
    {
        // A rendelés ideje percre pontosan, mint az adatbázisban.
        DateTime now = DateTime.Now;
        Order order = new()
        {
            CustomerName = input.CustomerName,
            Address = input.Address,
            OrderedAt = new DateTime(now.Year, now.Month, now.Day,
                                     now.Hour, now.Minute, 0),
            IsDelivered = false
        };
        for (int i = 0; i < input.Items.Count; i++)
        {
            Pizza? pizza = await context.Pizzas.FindAsync(input.Items[i].PizzaId);
            if (pizza is null)
            {
                // A kulcsban az index is benne van: Items[1].PizzaId.
                ModelState.AddModelError($"Items[{i}].PizzaId", "Nincs ilyen pizza.");
                continue;
            }
            order.OrderItems.Add(new OrderItem
            {
                Pizza = pizza,
                Quantity = input.Items[i].Quantity!.Value
            });
        }
        // Mentés csak a legvégén: egyetlen hibás tétel miatt semmi nem kerül be.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        context.Orders.Add(order);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, ToDto(order));
    }

    // DELETE: api/orders/4
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        Order? order = await context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order is null)
        {
            return NotFound();
        }
        // A kiszállított rendelés ütközés: 409, nem 400.
        if (order.IsDelivered)
        {
            return Problem(detail: "Kiszállított rendelés nem mondható le.",
                statusCode: StatusCodes.Status409Conflict);
        }
        // Előbb a tételek, mert a külső kulcs védi a rendelést.
        context.OrderItems.RemoveRange(order.OrderItems);
        context.Orders.Remove(order);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private static OrderDto ToDto(Order order)
    {
        List<OrderItemDto> items = order.OrderItems
            .OrderBy(i => i.Id)
            .Select(i => new OrderItemDto
            {
                Pizza = i.Pizza.Name,
                Quantity = i.Quantity,
                UnitPrice = i.Pizza.Price,
                LineTotal = i.Quantity * i.Pizza.Price
            })
            .ToList();
        return new OrderDto
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            Address = order.Address,
            OrderedAt = order.OrderedAt,
            IsDelivered = order.IsDelivered,
            Items = items,
            Total = items.Sum(i => i.LineTotal)
        };
    }
}
