namespace RestaurantOrderingSystem.Models
{
    // Stores a customization selected by the customer
    public class CartCustomization
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal AdditionalPrice { get; set; }
    }
}