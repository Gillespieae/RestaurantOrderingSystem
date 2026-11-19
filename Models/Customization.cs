using System.ComponentModel.DataAnnotations;

namespace RestaurantOrderingSystem.Models
{
    public class Customization
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        public decimal AdditionalPrice { get; set; }
    }
}