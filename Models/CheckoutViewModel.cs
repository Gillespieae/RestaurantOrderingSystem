using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RestaurantOrderingSystem.Models
{
    // Contains the information required to place an order
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Enter your first name.")]
        [StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter your last name.")]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter your email address.")]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter your phone number.")]
        [Phone]
        [StringLength(30)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [RegularExpression("Pickup|Delivery")]
        [Display(Name = "Order Type")]
        public string OrderType { get; set; } = "Pickup";

        [StringLength(150)]
        [Display(Name = "Street Address")]
        public string? StreetAddress { get; set; }

        [StringLength(30)]
        [Display(Name = "Apartment (Optional)")]
        public string? Apartment { get; set; }

        [StringLength(60)]
        public string? City { get; set; }

        [StringLength(30)]
        public string? State { get; set; }

        [StringLength(10)]
        [RegularExpression(@"^\d{5}(-\d{4})?$",
            ErrorMessage = "Enter a valid ZIP code.")]
        [Display(Name = "ZIP Code")]
        public string? ZipCode { get; set; }

        [Required]
        [RegularExpression("DemoCard|Cash")]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = "DemoCard";

        [StringLength(100)]
        [Display(Name = "Cardholder Name")]
        public string? CardholderName { get; set; }

        [RegularExpression("4242|5555|1234",
            ErrorMessage = "Select a valid demo card.")]
        [Display(Name = "Demo Card")]
        public string? SelectedCard { get; set; } = "4242";

        [Display(Name = "Remember this demo card for this session")]
        public bool RememberCard { get; set; }

        // These values must come from the server
        [BindNever]
        [ValidateNever]
        public string? SavedCard { get; set; }

        [BindNever]
        [ValidateNever]
        public List<CartItem> Items { get; set; }
            = new List<CartItem>();

        public const decimal DeliveryCharge = 3.99m;

        public decimal Subtotal =>
            Items.Sum(item => item.LineTotal);

        public decimal DeliveryFee =>
            OrderType == "Delivery" ? DeliveryCharge : 0m;

        public decimal Total =>
            Subtotal + DeliveryFee;
    }
}