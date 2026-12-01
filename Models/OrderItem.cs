using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantOrderingSystem.Models
{
    // Represents a food item belonging to an order
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }

        public int MenuItemId { get; set; }

        [ForeignKey("MenuItemId")]
        public virtual MenuItem? MenuItem { get; set; }

        [Range(1, 20)]
        public int Quantity { get; set; } = 1;

        // Preserve the original item name and purchase price
        [StringLength(100)]
        public string? ItemName { get; set; }

        public decimal? UnitPrice { get; set; }

        [StringLength(1000)]
        public string SelectedCustomizations { get; set; }
            = string.Empty;
    }
}