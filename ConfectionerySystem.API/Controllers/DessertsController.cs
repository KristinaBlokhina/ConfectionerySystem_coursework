using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConfectionerySystem.DAL;
using ConfectionerySystem.Models;

namespace ConfectionerySystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DessertsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DessertsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Dessert>>> GetDesserts()
        {
            return await _context.Desserts.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Dessert>> GetDessert(int id)
        {
            var dessert = await _context.Desserts.FindAsync(id);
            if (dessert == null)
                return NotFound();
            return dessert;
        }

        [HttpPost]
        public async Task<ActionResult<Dessert>> CreateDessert(Dessert dessert)
        {
            _context.Desserts.Add(dessert);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetDessert), new { id = dessert.Id }, dessert);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDessert(int id, Dessert dessert)
        {
            if (id != dessert.Id)
                return BadRequest();

            _context.Entry(dessert).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDessert(int id)
        {
            var dessert = await _context.Desserts.FindAsync(id);
            if (dessert == null)
                return NotFound();

            var hasOrders = await _context.OrderItems.AnyAsync(oi => oi.DessertId == id);
            if (hasOrders)
                return BadRequest(new { message = "Неможливо видалити десерт, який використовується в замовленнях" });

            _context.Desserts.Remove(dessert);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("categories")]
        public async Task<ActionResult<List<string>>> GetCategories()
        {
            var categories = await _context.Desserts
                .Select(d => d.Category)
                .Where(c => c != null)
                .Distinct()
                .ToListAsync();
            return Ok(categories ?? new List<string>());
        }
    }
}