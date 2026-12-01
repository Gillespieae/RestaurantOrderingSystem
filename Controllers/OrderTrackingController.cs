
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Services;
using RestaurantOrderingSystem.Models;

namespace RestaurantOrderingSystem.Controllers
{
    public class OrderTrackingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderTrackingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: OrderTracking
        public async Task<IActionResult> Index(int? id)
        {
            if (id.HasValue)
            {
                var order = await _context.Orders
                    .Include(o => o.Customer)
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Order not found with the specified number."
                    );
                }

                var singleList = order != null
                    ? new List<Order> { order }
                    : new List<Order>();

                return View(singleList);
            }

            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .ToListAsync();

            return View(orders);
        }

        // GET: OrderTracking/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please enter a valid order number."
                );

                return View("Index", new List<Order>());
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Order not found. Please check your order number."
                );

                return View("Index", new List<Order>());
            }

            return View("TrackedOrderInfo", order);
        }

        // POST: OrderTracking/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            if (!Enum.TryParse<OrderStatus>(
                    status, true, out var parsedStatus)
                || !Enum.IsDefined(parsedStatus))
            {
                return BadRequest("Invalid order status.");
            }

            order.OrderStatus = parsedStatus;

            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(Details),
                new { id = order.Id }
            );
        }
    }
}
