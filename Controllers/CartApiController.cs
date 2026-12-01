
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Models;
using RestaurantOrderingSystem.Services;

namespace RestaurantOrderingSystem.Controllers
{
    /// <summary>
    /// Provides REST API endpoints for managing the shopping cart.
    /// </summary>
    [ApiController]
    [Route("api/cart")]
    public class CartApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly CartService _cartService;
        private readonly MenuCustomizationCatalog _catalog;

        /// <summary>
        /// Gives the controller access to the database,
        /// cart and customization options.
        /// </summary>
        /// <param name="context">Application database context.</param>
        /// <param name="cartService">Customer's shopping cart service.</param>
        /// <param name="catalog">Allowed customization options.</param>
        public CartApiController(
            ApplicationDbContext context,
            CartService cartService,
            MenuCustomizationCatalog catalog)
        {
            _context = context;
            _cartService = cartService;
            _catalog = catalog;
        }

        /// <summary>
        /// Returns all cart items, total price and item count.
        /// </summary>
        [HttpGet]
        public IActionResult GetCart()
        {
            return CartResponse(_cartService.GetItems());
        }

        /// <summary>
        /// Returns one item from the customer's cart.
        /// </summary>
        /// <param name="id">Unique cart entry ID.</param>
        [HttpGet("{id:guid}")]
        public IActionResult GetItem(Guid id)
        {
            var item = _cartService.GetItems()
                .FirstOrDefault(i => i.Id == id);

            if (item == null)
            {
                return NotFound(new
                {
                    message = "Cart item not found."
                });
            }

            return Ok(item);
        }

        /// <summary>
        /// Validates and adds a selected menu item to the cart.
        /// </summary>
        /// <param name="request">
        /// Menu item ID, quantity and customization IDs.
        /// </param>
        [HttpPost]
        [HttpPost("/cart/add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(
            [FromBody] AddCartItemRequest request)
        {
            // Find the selected item in the database
            var menuItem = await _context.MenuItems
                .Include(m => m.CategoryNavigation)
                .FirstOrDefaultAsync(m => m.Id == request.MenuItemId);

            if (menuItem == null)
            {
                return NotFound(new
                {
                    message = "Menu item not found."
                });
            }

            if (!menuItem.IsAvailable)
            {
                return BadRequest(new
                {
                    message = "This item is currently unavailable."
                });
            }

            if (request.CustomizationIds == null)
            {
                return BadRequest(new
                {
                    message = "Invalid customization selected."
                });
            }

            var ids = request.CustomizationIds;

            var availableOptions =
                _catalog.GetOptions(
                    menuItem.Id,
                    menuItem.CategoryNavigation?.Name);

            var selectedOptions = availableOptions
                .Where(option => ids.Contains(option.Id))
                .ToList();

            // Reject invalid or repeated customization IDs
            if (selectedOptions.Count != ids.Count)
            {
                return BadRequest(new
                {
                    message = "Invalid customization selected."
                });
            }

            // Prevent customers from adding and removing
            // the same ingredient at the same time.
            // Also prevent conflicting options for fries,
            // drinks, salads and soup.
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
                return BadRequest(new
                {
                    message = "Please remove conflicting customizations."
                });
            }

            var cart = _cartService.GetItems();

            // Find an existing item with identical customizations
            var existingItem = cart.FirstOrDefault(item =>
                item.MenuItemId == menuItem.Id &&
                item.Customizations
                    .Select(c => c.Id)
                    .OrderBy(id => id)
                    .SequenceEqual(ids.OrderBy(id => id)));

            if (existingItem != null)
            {
                // Prevent the combined quantity from exceeding 20
                if (existingItem.Quantity + request.Quantity > 20)
                {
                    return BadRequest(new
                    {
                        message = "The maximum quantity is 20."
                    });
                }

                existingItem.Quantity += request.Quantity;
            }
            else
            {
                // Create a separate cart entry for a new combination
                cart.Add(new CartItem
                {
                    MenuItemId = menuItem.Id,
                    Name = menuItem.Name,
                    ImageUrl = menuItem.ImageUrl ?? string.Empty,
                    BasePrice = menuItem.Price,
                    Quantity = request.Quantity,
                    Customizations = selectedOptions
                });
            }

            _cartService.SaveItems(cart);

            return CartResponse(
                cart,
                "Item added to cart successfully."
            );
        }

        /// <summary>
        /// Updates the quantity of a cart item.
        /// </summary>
        /// <param name="id">Unique cart entry ID.</param>
        /// <param name="request">New quantity from the customer.</param>
        [HttpPut("{id:guid}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(
            Guid id,
            [FromBody] UpdateCartItemRequest request)
        {
            var cart = _cartService.GetItems();

            var item = cart.FirstOrDefault(i => i.Id == id);

            if (item == null)
            {
                return NotFound(new
                {
                    message = "Cart item not found."
                });
            }

            if (request.Quantity < 1 || request.Quantity > 20)
            {
                return BadRequest(new
                {
                    message = "Quantity must be between 1 and 20."
                });
            }

            // Check availability before increasing quantity
            if (request.Quantity > item.Quantity)
            {
                var menuItem = await _context.MenuItems
                    .FindAsync(item.MenuItemId);

                if (menuItem == null || !menuItem.IsAvailable)
                {
                    return BadRequest(new
                    {
                        message = "This item is currently unavailable."
                    });
                }
            }

            item.Quantity = request.Quantity;

            _cartService.SaveItems(cart);

            return CartResponse(
                cart,
                "Quantity updated successfully."
            );
        }

        /// <summary>
        /// Supports the original user story's quantity update route.
        /// </summary>
        /// <param name="request">Cart entry ID and new quantity.</param>
        [HttpPost("/cart/update")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> UpdateFromStory(
            [FromBody] UpdateCartItemRequest request)
        {
            return UpdateQuantity(request.Id, request);
        }

        /// <summary>
        /// Removes an item from the customer's shopping cart.
        /// </summary>
        /// <param name="id">Unique cart entry ID.</param>
        [HttpDelete("{id:guid}")]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveItem(Guid id)
        {
            var cart = _cartService.GetItems();

            var item = cart.FirstOrDefault(i => i.Id == id);

            if (item == null)
            {
                return NotFound(new
                {
                    message = "Cart item not found."
                });
            }

            cart.Remove(item);

            _cartService.SaveItems(cart);

            return CartResponse(
                cart,
                "Item removed from cart."
            );
        }

        /// <summary>
        /// Supports the original user story's remove route.
        /// </summary>
        /// <param name="request">ID of the cart item to remove.</param>
        [HttpPost("/cart/remove")]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromStory(
            [FromBody] RemoveCartItemRequest request)
        {
            return RemoveItem(request.Id);
        }

        /// <summary>
        /// Creates a JSON response containing the updated cart.
        /// </summary>
        /// <param name="items">Items currently in the cart.</param>
        /// <param name="message">Optional feedback message.</param>
        private IActionResult CartResponse(
            List<CartItem> items,
            string message = "")
        {
            return Ok(new
            {
                items,
                total = items.Sum(item => item.LineTotal),
                itemCount = items.Sum(item => item.Quantity),
                message
            });
        }
    }
}
