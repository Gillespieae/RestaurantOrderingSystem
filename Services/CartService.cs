using System.Text.Json;
using RestaurantOrderingSystem.Models;

namespace RestaurantOrderingSystem.Services
{
    /// <summary>
    /// Manages the customer's shopping cart using session.
    /// </summary>
    public class CartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        private const string CartKey = "ShoppingCart";

        /// <summary>
        /// Gives the service access to the current customer's session.
        /// </summary>
        /// <param name="httpContextAccessor">
        /// Access to the current HTTP request.
        /// </param>
        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Gets all items currently in the cart.
        /// </summary>
        public List<CartItem> GetItems()
        {
            var session = _httpContextAccessor.HttpContext!.Session;

            var cartJson = session.GetString(CartKey);

            // Return an empty cart if nothing has been added
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }

            return JsonSerializer.Deserialize<List<CartItem>>(cartJson)
                ?? new List<CartItem>();
        }

        /// <summary>
        /// Saves the updated cart in the session.
        /// </summary>
        /// <param name="items">Items currently in the cart.</param>
        public void SaveItems(List<CartItem> items)
        {
            var session = _httpContextAccessor.HttpContext!.Session;

            // Convert the cart to JSON before storing it
            var cartJson = JsonSerializer.Serialize(items);

            session.SetString(CartKey, cartJson);
        }

        /// <summary>
        /// Calculates the total price of the cart.
        /// </summary>
        public decimal GetTotal()
        {
            return GetItems().Sum(item => item.LineTotal);
        }

        /// <summary>
        /// Gets the total quantity of items in the cart.
        /// </summary>
        public int GetItemCount()
        {
            return GetItems().Sum(item => item.Quantity);
        }

        /// <summary>
        /// Clears the cart after an order is completed.
        /// </summary>
        public void ClearCart()
        {
            var session = _httpContextAccessor.HttpContext!.Session;

            session.Remove(CartKey);
        }
    }
}