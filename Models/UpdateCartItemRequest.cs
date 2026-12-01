using System.ComponentModel.DataAnnotations;

namespace RestaurantOrderingSystem.Models
{
    // Contains the new quantity for a cart item
    public class UpdateCartItemRequest
    {
        public Guid Id { get; set; }

        [Range(1, 20)]
        public int Quantity { get; set; }
    }
}