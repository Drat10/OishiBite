// CartManager.cs
using OishiBite.Models.Cart;

namespace OishiBite.Services
{
    public class CartManager : ICartManager
    {
        private readonly ICartService _cartService;
        private readonly IRecommendationService _recService;
        private readonly ITrendingService _trendingService;

        public CartManager(ICartService cartService, IRecommendationService recService, ITrendingService trendingService)
        {
            _cartService = cartService;
            _recService = recService;
            _trendingService = trendingService;
        }

        public async Task AddToCartAsync(string userId, int M_Id, int quantity)
        {
            await _cartService.AddToCartAsync(userId, M_Id, quantity);
            await _recService.TrackUserActivityAsync(userId, M_Id, "AddToCart");
            await _trendingService.TrackTrendingAsync(M_Id);
            await _trendingService.UpdateAllTrendingScoresAsync();
        }

        public Task<List<CartItem>> GetCartItemsAsync(string userId) => _cartService.GetUserCartAsync(userId);
        public Task UpdateQuantityAsync(string userId, int cartItemId, int quantity) => _cartService.UpdateQuantityAsync(userId, cartItemId, quantity);
        public Task RemoveFromCartAsync(string userId, int cartItemId) => _cartService.RemoveFromCartAsync(userId, cartItemId);
        public Task ClearCartAsync(string userId) => _cartService.ClearCartAsync(userId);
        public async Task IncreaseQuantityAsync(string userId, int cartItemId)
        {
            var cartItems = await _cartService.GetUserCartAsync(userId);
            var item = cartItems.FirstOrDefault(x => x.CartItemId == cartItemId);
            if (item != null)
            {
                await _cartService.UpdateQuantityAsync(userId, cartItemId, item.Quantity + 1);
            }
        }

        public async Task DecreaseQuantityAsync(string userId, int cartItemId)
        {
            var cartItems = await _cartService.GetUserCartAsync(userId);
            var item = cartItems.FirstOrDefault(x => x.CartItemId == cartItemId);
            if (item != null && item.Quantity > 1)
            {
                await _cartService.UpdateQuantityAsync(userId, cartItemId, item.Quantity - 1);
            }
            else if (item != null && item.Quantity == 1)
            {
                // Optionally remove item if quantity reaches zero
                await _cartService.RemoveFromCartAsync(userId, cartItemId);
            }
        }

    }
}
