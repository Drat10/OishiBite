// ICartService.cs
using OishiBite.Models.Cart;

namespace OishiBite.Services
{
    public interface ICartService
    {
        Task<List<CartItem>> GetUserCartAsync(string userId);
        Task AddToCartAsync(string userId, int M_Id, int quantity);
        Task UpdateQuantityAsync(string userId, int cartItemId, int newQuantity);
        Task RemoveFromCartAsync(string userId, int cartItemId);
        Task ClearCartAsync(string userId);
        Task<int> GetCartItemCountAsync(string userId);
    }
}
