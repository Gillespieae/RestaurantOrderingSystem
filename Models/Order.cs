using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantOrderingSystem.Models
{
    // Represents an order placed by a customer
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public OrderStatus OrderStatus { get; set; }
            = OrderStatus.Pending;

        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();

        [Required]
        [StringLength(20)]
        public string OrderType { get; set; } = "Pickup";

        [StringLength(300)]
        public string? DeliveryAddress { get; set; }

        public decimal DeliveryFee { get; set; }

        [Required]
        [StringLength(20)]
        public string PaymentMethod { get; set; } = "NotRecorded";

        [Required]
        [StringLength(20)]
        public string PaymentStatus { get; set; } = "NotRecorded";

        // Only store the last four digits of the demo card
        [StringLength(4)]
        public string? CardLastFour { get; set; }

        // Preserve the total at the time of purchase
        public decimal? TotalAmount { get; set; }
    }
}