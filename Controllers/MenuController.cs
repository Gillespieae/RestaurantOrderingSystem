
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Models;
using RestaurantOrderingSystem.Services;

namespace RestaurantOrderingSystem.Controllers
{
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly MenuCustomizationCatalog _catalog;

        public MenuController(
            ApplicationDbContext context,
            MenuCustomizationCatalog catalog)
        {
            _context = context;
            _catalog = catalog;
        }

        // Display all menu items from SQLite
        public async Task<IActionResult> Index()
        {
            var menuItems = await _context.MenuItems
                .Include(m => m.CategoryNavigation)
                .AsNoTracking()
                .ToListAsync();

            foreach (var item in menuItems)
            {
                item.Category = item.CategoryNavigation?.Name ?? "";
            }

            return View(menuItems);
        }

        // Display details for one item
        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.MenuItems
                .Include(m => m.CategoryNavigation)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (item == null)
                return NotFound();

            item.Category = item.CategoryNavigation?.Name ?? "";

            return View(item);
        }

        // Display customization options
        public async Task<IActionResult> Customize(int id)
        {
            var item = await _context.MenuItems
                .Include(m => m.CategoryNavigation)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (item == null)
                return NotFound();

            if (!item.IsAvailable)
                return BadRequest("This menu item is currently unavailable.");

            item.Category = item.CategoryNavigation?.Name ?? "";

            // Get the allowed customization options for this menu item
            // and convert them to the model expected by the view.
            var customizations = _catalog.GetOptions(item.Id, item.Category)
                .Select(option => new Customization
                {
                    Id = option.Id,
                    Name = option.Name,
                    AdditionalPrice = option.AdditionalPrice
                })
                .ToList();

            ViewBag.Customizations = customizations;
            return View(item);
        }

        // GET: Menu/Create
        public async Task<IActionResult> Create()
        {
            await LoadCategories();
            return View();
        }

        // POST: Menu/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,Description,Price,CategoryId,IsAvailable")] MenuItem menuItem)
        {
            ModelState.Remove(nameof(MenuItem.CategoryNavigation));

            if (!await _context.Categories.AnyAsync(c => c.Id == menuItem.CategoryId))
            {
                ModelState.AddModelError(
                    nameof(MenuItem.CategoryId),
                    "Select a valid category.");
            }

            if (ModelState.IsValid)
            {
                _context.MenuItems.Add(menuItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadCategories(menuItem.CategoryId);
            return View(menuItem);
        }

        // GET: Menu/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var menuItem = await _context.MenuItems.FindAsync(id);

            if (menuItem == null)
                return NotFound();

            await LoadCategories(menuItem.CategoryId);
            return View(menuItem);
        }

        // POST: Menu/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Name,Description,Price,CategoryId,IsAvailable")] MenuItem updatedItem)
        {
            if (id != updatedItem.Id)
                return NotFound();

            ModelState.Remove(nameof(MenuItem.CategoryNavigation));

            if (!await _context.Categories.AnyAsync(c => c.Id == updatedItem.CategoryId))
            {
                ModelState.AddModelError(
                    nameof(MenuItem.CategoryId),
                    "Select a valid category.");
            }

            if (ModelState.IsValid)
            {
                var existingItem = await _context.MenuItems.FindAsync(id);

                if (existingItem == null)
                    return NotFound();

                existingItem.Name = updatedItem.Name;
                existingItem.Description = updatedItem.Description;
                existingItem.Price = updatedItem.Price;
                existingItem.CategoryId = updatedItem.CategoryId;
                existingItem.IsAvailable = updatedItem.IsAvailable;

                // Preserve the existing food image.
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadCategories(updatedItem.CategoryId);
            return View(updatedItem);
        }

        // GET: Menu/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var menuItem = await _context.MenuItems
                .Include(m => m.CategoryNavigation)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (menuItem == null)
                return NotFound();

            menuItem.Category = menuItem.CategoryNavigation?.Name ?? "";
            return View(menuItem);
        }

        // POST: Menu/Delete/5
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
                    TempData["ErrorMessage"] =
                        "Cannot delete this item because existing orders may reference it.";

                    return RedirectToAction(nameof(Delete), new { id });
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // Change item availability
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetAvailability(int id, bool isAvailable)
        {
            var menuItem = await _context.MenuItems.FindAsync(id);

            if (menuItem == null)
                return NotFound();

            menuItem.IsAvailable = isAvailable;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Load category dropdowns
        private async Task LoadCategories(int? selectedCategoryId = null)
        {
            var categories = await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewData["CategoryId"] = new SelectList(
                categories, "Id", "Name", selectedCategoryId);
        }
    }
}
