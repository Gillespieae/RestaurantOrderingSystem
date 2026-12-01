using System.ComponentModel.DataAnnotations;

namespace RestaurantOrderingSystem.Models
{
    // Contains the information sent when adding an item to the cart
    public class AddCartItemRequest
    {
        [Range(1, int.MaxValue)]
        public int MenuItemId { get; set; }

        [Range(1, 20)]
        public int Quantity { get; set; }

        public List<int> CustomizationIds { get; set; }
            = new List<int>();
    }
}