using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Models;
using RestaurantOrderingSystem.Services;

namespace RestaurantOrderingSystem.Controllers
{
    public class MenuController(ApplicationDbContext context) : Controller
    {
        private readonly ApplicationDbContext _context = context;

        // Displays all menu items
        public async Task<IActionResult> Index()
        {
            var menuItems = await _context.MenuItems
                .Include(m => m.CategoryNavigation)
                .ToListAsync();
            return View(menuItems);
        }

        // Displays details for one menu item
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.MenuItems
                .Include(m => m.CategoryNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (item == null) return NotFound();

            return View(item);
        }

        // Displays customizations for one menu item
        public async Task<IActionResult> Customize(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.MenuItems
                .Include(m => m.CategoryNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (item == null) return NotFound();

            if (!item.IsAvailable)
            {
                return BadRequest("This menu item is currently unavailable.");
            }

            var customizations = new List<Customization>
            {
                new() { Id = 1, Name = "Add Cheese", AdditionalPrice = 1.00m },
                new() { Id = 2, Name = "Add Bacon", AdditionalPrice = 1.50m },
                new() { Id = 3, Name = "Add Tomato", AdditionalPrice = 0.50m },
                new() { Id = 4, Name = "Add Lettuce", AdditionalPrice = 0.50m },
                new() { Id = 5, Name = "Add Onion", AdditionalPrice = 0.50m },
                new() { Id = 6, Name = "Add Pickles", AdditionalPrice = 0.50m },
                new() { Id = 7, Name = "No Tomato", AdditionalPrice = 0.00m },
                new() { Id = 8, Name = "No Lettuce", AdditionalPrice = 0.00m },
                new() { Id = 9, Name = "No Onion", AdditionalPrice = 0.00m },
                new() { Id = 10, Name = "No Pickles", AdditionalPrice = 0.00m },
                new() { Id = 11, Name = "No Cheese", AdditionalPrice = 0.00m },
                new() { Id = 12, Name = "Extra Sauce", AdditionalPrice = 0.50m }
            };

            ViewBag.Customizations = customizations;

            return View(item);
        }

        // GET: MenuItems/Create
        public async Task<IActionResult> Create()
        {
            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            return View();
        }

        // POST: MenuItems/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Price,CategoryId,IsAvailable")] MenuItem menuItem)
        {
            ModelState.Remove(nameof(MenuItem.CategoryNavigation));

            if (ModelState.IsValid)
            {
                _context.Add(menuItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", menuItem.CategoryId);
            return View(menuItem);
        }

        // GET: MenuItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem == null) return NotFound();

            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", menuItem.CategoryId);
            return View(menuItem);
        }

        // POST: MenuItems/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,CategoryId,IsAvailable")] MenuItem menuItem)
        {
            if (id != menuItem.Id) return NotFound();

            ModelState.Remove(nameof(MenuItem.CategoryNavigation));

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(menuItem);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.MenuItems.AnyAsync(e => e.Id == menuItem.Id))
                        return NotFound();
                    throw;
                }
            }

            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", menuItem.CategoryId);
            return View(menuItem);
        }

        // GET: MenuItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var menuItem = await _context.MenuItems
                .Include(m => m.CategoryNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (menuItem == null) return NotFound();

            return View(menuItem);
        }

        // POST: MenuItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem != null)
            {
                try
                {
                    _context.MenuItems.Remove(menuItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    TempData["ErrorMessage"] = "Cannot delete this menu item because existing orders reference it.";
                    return RedirectToAction(nameof(Delete), new { id });
                }
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetAvailability(int id, bool isAvailable)
        {
            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem == null)
            {
                return NotFound();
            }

            menuItem.IsAvailable = isAvailable;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


    }
}