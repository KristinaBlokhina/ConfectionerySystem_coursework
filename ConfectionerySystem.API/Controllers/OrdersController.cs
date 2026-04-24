using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConfectionerySystem.DAL;
using ConfectionerySystem.Models;

namespace ConfectionerySystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Dessert)
                .Select(o => new
                {
                    o.Id,
                    o.ClientId,
                    ClientName = o.Client != null ? o.Client.FullName : "Невідомий",
                    o.CreatedAt,
                    o.DesiredDeliveryDate,
                    o.Status,
                    o.TotalAmount,
                    o.PaidAmount,
                    o.Comment,
                    o.DeliveryAddress,
                    OrderItems = o.OrderItems.Select(oi => new
                    {
                        oi.Id,
                        oi.OrderId,
                        oi.DessertId,
                        DessertName = oi.Dessert != null ? oi.Dessert.Name : "Невідомий",
                        oi.Quantity,
                        oi.PriceAtOrder,
                        ItemTotal = oi.Quantity * oi.PriceAtOrder
                    }).ToList()
                })
                .ToListAsync();
            
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Dessert)
                .Where(o => o.Id == id)
                .Select(o => new
                {
                    o.Id,
                    o.ClientId,
                    ClientName = o.Client != null ? o.Client.FullName : "Невідомий",
                    o.CreatedAt,
                    o.DesiredDeliveryDate,
                    o.Status,
                    o.TotalAmount,
                    o.PaidAmount,
                    o.Comment,
                    o.DeliveryAddress,
                    OrderItems = o.OrderItems.Select(oi => new
                    {
                        oi.Id,
                        oi.OrderId,
                        oi.DessertId,
                        DessertName = oi.Dessert != null ? oi.Dessert.Name : "Невідомий",
                        oi.Quantity,
                        oi.PriceAtOrder
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (order == null)
                return NotFound();
            
            return Ok(order);
        }

        // СПРОЩЕНИЙ POST МЕТОД
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            try
            {
                Console.WriteLine("=== Отримано запит на створення замовлення ===");
                Console.WriteLine($"ClientId: {request.ClientId}");
                Console.WriteLine($"DesiredDeliveryDate: {request.DesiredDeliveryDate}");
                Console.WriteLine($"Comment: {request.Comment}");
                Console.WriteLine($"OrderItems count: {request.OrderItems?.Count ?? 0}");

                if (request.OrderItems == null || request.OrderItems.Count == 0)
                {
                    return BadRequest(new { message = "Додайте хоча б один десерт до замовлення" });
                }

                foreach (var item in request.OrderItems)
                {
                    Console.WriteLine($"  DessertId: {item.DessertId}, Quantity: {item.Quantity}, PriceAtOrder: {item.PriceAtOrder}");
                }

                // Перевірка клієнта
                var client = await _context.Clients.FindAsync(request.ClientId);
                if (client == null)
                {
                    return BadRequest(new { message = "Клієнта не знайдено" });
                }

                // Створення замовлення
                var order = new Order
                {
                    ClientId = request.ClientId,
                    DesiredDeliveryDate = request.DesiredDeliveryDate,
                    Comment = request.Comment,
                    DeliveryAddress = request.DeliveryAddress,
                    CreatedAt = DateTime.Now,
                    Status = "Нове",
                    PaidAmount = 0,
                    OrderItems = new List<OrderItem>()
                };

                // Додавання позицій
                foreach (var item in request.OrderItems)
                {
                    order.OrderItems.Add(new OrderItem
                    {
                        DessertId = item.DessertId,
                        Quantity = item.Quantity,
                        PriceAtOrder = item.PriceAtOrder
                    });
                }

                // Розрахунок загальної суми
                order.TotalAmount = order.OrderItems.Sum(x => x.Quantity * x.PriceAtOrder);
                Console.WriteLine($"TotalAmount: {order.TotalAmount}");

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                Console.WriteLine($"Замовлення створено з ID: {order.Id}");

                return Ok(order);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            order.Status = status;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{id}/payment")]
        public async Task<IActionResult> AddPayment(int id, [FromBody] PaymentRequest request)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            var remaining = order.TotalAmount - order.PaidAmount;
            if (request.Amount > remaining)
            {
                return BadRequest(new { message = $"Сума оплати не може перевищувати залишок ({remaining} ₴)" });
            }

            var payment = new Payment
            {
                OrderId = id,
                Amount = request.Amount,
                PaymentMethod = request.PaymentMethod,
                PaymentDate = DateTime.Now,
                Status = "Виконано"
            };
            
            _context.Payments.Add(payment);
            order.PaidAmount += request.Amount;
            await _context.SaveChangesAsync();

            return Ok(new { order.PaidAmount, Remaining = order.TotalAmount - order.PaidAmount });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            if (order.Payments != null && order.Payments.Any())
                _context.Payments.RemoveRange(order.Payments);

            if (order.OrderItems != null && order.OrderItems.Any())
                _context.OrderItems.RemoveRange(order.OrderItems);

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    // Класи для запитів
    public class CreateOrderRequest
    {
        public int ClientId { get; set; }
        public DateTime DesiredDeliveryDate { get; set; }
        public string? Comment { get; set; }
        public string? DeliveryAddress { get; set; }
        public List<OrderItemRequest> OrderItems { get; set; } = new();
    }

    public class OrderItemRequest
    {
        public int DessertId { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtOrder { get; set; }
    }

    public class PaymentRequest
    {
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = "Готівка";
    }
}