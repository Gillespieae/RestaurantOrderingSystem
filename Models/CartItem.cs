using System.ComponentModel.DataAnnotations;

namespace RestaurantOrderingSystem.Models
{
    // Represents one item in the customer's shopping cart
    public class CartItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public int MenuItemId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public decimal BasePrice { get; set; }

        [Range(1, 20)]
        public int Quantity { get; set; } = 1;

        public List<CartCustomization> Customizations { get; set; }
            = new List<CartCustomization>();

        // Calculate the price of one item including extras
        public decimal UnitPrice =>
            BasePrice + Customizations.Sum(c => c.AdditionalPrice);

        // Calculate the price for the selected quantity
        public decimal LineTotal => UnitPrice * Quantity;
    }
}