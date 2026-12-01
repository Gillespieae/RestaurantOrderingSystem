namespace RestaurantOrderingSystem.Models
{
    // Identifies the cart item that should be removed
    public class RemoveCartItemRequest
    {
        public Guid Id { get; set; }
    }
}