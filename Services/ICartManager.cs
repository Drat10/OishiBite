// ICartManager.cs
using OishiBite.Models.Cart;

namespace OishiBite.Services
{
    public interface ICartManager
    {
        Task<List<CartItem>> GetCartItemsAsync(string userId);
        Task AddToCartAsync(string userId, int M_Id, int quantity);
        Task UpdateQuantityAsync(string userId, int cartItemId, int quantity);
        Task RemoveFromCartAsync(string userId, int cartItemId);
        Task ClearCartAsync(string userId);
        Task IncreaseQuantityAsync(string userId, int cartItemId);
        Task DecreaseQuantityAsync(string userId, int cartItemId);

    }
}
