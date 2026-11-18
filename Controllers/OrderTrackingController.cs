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
                    ModelState.AddModelError(string.Empty, "Order not found with the specified number.");
                }

                // Pass single order or list depending on your view structure; 
                // here we pass a list containing the searched order or empty if searching by ID
                var singleList = order != null ? new List<Order> { order } : new List<Order>();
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
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (order == null)
            {
                ModelState.AddModelError("", "Order not found.");
                return View("Index");   
            }

            return View("TrackedOrderInfo", order);
        }
    }
}