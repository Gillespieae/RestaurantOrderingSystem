
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Models;
using RestaurantOrderingSystem.Services;

namespace RestaurantOrderingSystem.Controllers
{
    /// <summary>
    /// Displays the shopping cart and allows customers
    /// to edit existing item customizations.
    /// </summary>
    public class CartController : Controller
    {
        private readonly CartService _cartService;
        private readonly ApplicationDbContext _context;
        private readonly MenuCustomizationCatalog _catalog;

        /// <summary>
        /// Provides access to the cart, database and customizations.
        /// </summary>
        /// <param name="cartService">Customer's shopping cart.</param>
        /// <param name="context">Application database context.</param>
        /// <param name="catalog">Available customization options.</param>
        public CartController(
            CartService cartService,
            ApplicationDbContext context,
            MenuCustomizationCatalog catalog)
        {
            _cartService = cartService;
            _context = context;
            _catalog = catalog;
        }

        /// <summary>
        /// Displays the customer's shopping cart.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            return View(_cartService.GetItems());
        }

        /// <summary>
        /// Displays the customization page for an existing cart item.
        /// </summary>
        /// <param name="id">Unique cart item identifier.</param>
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var cart = _cartService.GetItems();

            var item = cart.FirstOrDefault(i => i.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            var menuItem = await _context.MenuItems
                .Include(m => m.CategoryNavigation)
                .FirstOrDefaultAsync(m => m.Id == item.MenuItemId);

            if (menuItem == null || !menuItem.IsAvailable)
            {
                TempData["CartError"] =
                    "This menu item is currently unavailable.";

                return RedirectToAction(nameof(Index));
            }

            var options = _catalog.GetOptions(
                    item.MenuItemId,
                    menuItem.CategoryNavigation?.Name)
                .ToList();

            return ShowEdit(item, menuItem, options);
        }

        /// <summary>
        /// Validates and saves changes to an existing cart item.
        /// </summary>
        /// <param name="id">Unique cart item identifier.</param>
        /// <param name="customizationIds">
        /// Customizations selected by the customer.
        /// </param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveCustomizations(
            Guid id,
            List<int>? customizationIds)
        {
            var cart = _cartService.GetItems();

            var item = cart.FirstOrDefault(i => i.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            var menuItem = await _context.MenuItems
                .Include(m => m.CategoryNavigation)
                .FirstOrDefaultAsync(m => m.Id == item.MenuItemId);

            if (menuItem == null || !menuItem.IsAvailable)
            {
                TempData["CartError"] =
                    "This menu item is currently unavailable.";

                return RedirectToAction(nameof(Index));
            }

            // An empty selection means no extra customizations
            var ids = customizationIds ?? new List<int>();

            var options = _catalog.GetOptions(
                    item.MenuItemId,
                    menuItem.CategoryNavigation?.Name)
                .ToList();

            var selectedOptions = options
                .Where(option => ids.Contains(option.Id))
                .ToList();

            // Reject invalid or repeated customization IDs
            if (!ModelState.IsValid ||
                selectedOptions.Count != ids.Count)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid customization selected."
                );

                return ShowEdit(item, menuItem, options, ids);
            }

            // Prevent contradictory customization choices
            // for burgers, fries, drinks, salads, and soup
            if ((ids.Contains(1) && ids.Contains(11)) ||
                (ids.Contains(3) && ids.Contains(7)) ||
                (ids.Contains(4) && ids.Contains(8)) ||
                (ids.Contains(5) && ids.Contains(9)) ||
                (ids.Contains(6) && ids.Contains(10)) ||
                (ids.Contains(18) && ids.Contains(19)) ||
                (ids.Contains(22) && ids.Contains(23)) ||
                (ids.Contains(24) && ids.Contains(25)) ||
                (ids.Contains(28) && ids.Contains(29)))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please remove conflicting customizations."
                );

                return ShowEdit(item, menuItem, options, ids);
            }

            // Check whether another cart entry already has
            // the same food item and customizations
            var matchingItem = cart.FirstOrDefault(other =>
                other.Id != item.Id &&
                other.MenuItemId == item.MenuItemId &&
                other.Customizations
                    .Select(option => option.Id)
                    .OrderBy(optionId => optionId)
                    .SequenceEqual(
                        ids.OrderBy(optionId => optionId)
                    )
            );

            if (matchingItem != null)
            {
                if (matchingItem.Quantity + item.Quantity > 20)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "The combined quantity cannot exceed 20."
                    );

                    return ShowEdit(item, menuItem, options, ids);
                }

                // Combine identical items into one cart entry
                item.Quantity += matchingItem.Quantity;

                cart.Remove(matchingItem);
            }

            // Update the existing item using trusted server prices
            item.Name = menuItem.Name;

            item.BasePrice = menuItem.Price;

            item.ImageUrl = menuItem.ImageUrl ?? string.Empty;

            item.Customizations = selectedOptions;

            // Save the updated shopping cart
            _cartService.SaveItems(cart);

            TempData["CartSuccess"] =
                "Customizations updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Prepares the edit page without changing the saved cart.
        /// </summary>
        /// <param name="item">Existing cart item.</param>
        /// <param name="menuItem">Current menu information.</param>
        /// <param name="options">Available customizations.</param>
        /// <param name="selectedIds">Optional submitted selections.</param>
        private IActionResult ShowEdit(
            CartItem item,
            MenuItem menuItem,
            List<CartCustomization> options,
            List<int>? selectedIds = null)
        {
            var ids = selectedIds ?? item.Customizations
                .Select(option => option.Id)
                .ToList();

            ViewData["Options"] = options;

            var model = new CartItem
            {
                Id = item.Id,

                MenuItemId = item.MenuItemId,

                Name = menuItem.Name,

                ImageUrl = menuItem.ImageUrl ?? string.Empty,

                BasePrice = menuItem.Price,

                Quantity = item.Quantity,

                Customizations = options
                    .Where(option => ids.Contains(option.Id))
                    .ToList()
            };

            return View("Edit", model);
        }
    }
}
