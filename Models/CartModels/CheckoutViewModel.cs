using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using OishiBite.Models.Cart;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace OishiBite.Models.CartModels
{
    public class CheckoutViewModel
    {
        [BindNever]
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();

        [BindNever]
        public string ? UserId { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email Address")]
        public string? CustomerEmail { get; set; }

        [Required(ErrorMessage = "Shipping address is required")]
        [StringLength(500)]
        public string ShippingAddress { get; set; }

        [Required(ErrorMessage = "Please select a payment method")]
        public string PaymentMethod { get; set; }

        [BindNever]
        public IEnumerable<SelectListItem> PaymentMethods { get; set; } = Enumerable.Empty<SelectListItem>();

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        public string FullName { get; set; }

        [StringLength(1000)]
        [DataType(DataType.MultilineText)]
        public string? Notes { get; set; }

        // Khalti Payment Properties
        public string? KhaltiToken { get; set; }

        [BindNever]
        public decimal TotalAmount { get; set; }

        // Computed values
        public decimal Subtotal => CartItems?.Sum(item => item.Subtotal) ?? 0;

        public decimal DeliveryFee => IsEmpty ? 0 : 50m;

        public decimal Total => Subtotal + DeliveryFee;

        public bool IsEmpty => CartItems == null || !CartItems.Any();

        // Validation for payment method
        public bool IsPaymentMethodValid =>
            PaymentMethods?.Any(pm => pm.Value == PaymentMethod) ?? false;

        // Helper method to check if Khalti payment is selected
        public bool IsKhaltiPayment => PaymentMethod == "Khalti";

        // For display purposes
        public string FormattedTotal => $"Rs. {Total:N2}";
        public string FormattedSubtotal => $"Rs. {Subtotal:N2}";
        public string FormattedDeliveryFee => $"Rs. {DeliveryFee:N2}";
    }
}