using Microsoft.AspNetCore.Identity;
using OishiBite.Models.OrdersModels;
using System.ComponentModel.DataAnnotations;

namespace OishiBite.Models
{
    public class Users : IdentityUser
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Country { get; set; } = string.Empty;
        [Required]
        public string Phone {  get; set; } = string.Empty;

        [Required]
        public string ShippingAddress { get; set; } = string.Empty;

        public ICollection<Order>? Orders { get; set; } = new List<Order>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? ProfilePicturePath { get; set; }
    }
}
