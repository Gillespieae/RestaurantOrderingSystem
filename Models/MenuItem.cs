
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantOrderingSystem.Models
{
    public class MenuItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, 1000.00)]
        public decimal Price { get; set; }

        // Used by the existing menu pages
        [NotMapped]
        public string Category { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        // Database relationship
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category? CategoryNavigation { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();
    }
}
