using System.Collections.Generic;
using System.Linq;
using OishiBite.Models.Cart;

namespace OishiBite.Models.CartModels
{
    public class CartViewModel
    {
        private const decimal DeliveryCharge = 2.99m;

        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public string UserId { get; set; }

        public decimal Subtotal => Items?.Sum(item => item.Subtotal) ?? 0;
        public decimal DeliveryFee => IsEmpty ? 0 : DeliveryCharge;
        public decimal Total => Subtotal + DeliveryFee;
        public bool IsEmpty => Items == null || !Items.Any();
    }
}