using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantOrderingSystem.Models
{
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

        public int Quantity { get; set; } = 1;
    }
}