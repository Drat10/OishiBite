// CartService.cs
using Microsoft.EntityFrameworkCore;
using OishiBite.Data;
using OishiBite.Models.Cart;

namespace OishiBite.Services
{
    public class CartService : ICartService
    {
        private const int MaxQuantityPerItem = 50;
        private readonly ApplicationDbContext _context;

        public CartService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CartItem>> GetUserCartAsync(string userId)
        {
            return await _context.CartItems
                .Include(c => c.MenuItem)
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.AddedAt)
                .ToListAsync();
        }

        public async Task AddToCartAsync(string userId, int M_Id, int quantity)
        {
            var menuItem = await _context.MenuItems.FindAsync(M_Id)
                ?? throw new KeyNotFoundException($"Menu item with ID {M_Id} not found");

            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.M_Id == M_Id);

            if (existingItem != null)
            {
                existingItem.Quantity = Math.Min(existingItem.Quantity + quantity, MaxQuantityPerItem);
            }
            else
            {
                var cartItem = new CartItem
                {
                    UserId = userId,
                    M_Id = M_Id,
                    Quantity = quantity,
                    Price = menuItem.Price,
                    Name = menuItem.Name,
                    ImagePath = menuItem.ImagePath,
                    AddedAt = DateTime.UtcNow
                };

                await _context.CartItems.AddAsync(cartItem);
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdateQuantityAsync(string userId, int cartItemId, int newQuantity)
        {
            if (newQuantity < 1 || newQuantity > MaxQuantityPerItem)
                throw new ArgumentException($"Quantity must be between 1 and {MaxQuantityPerItem}");

            var item = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.CartItemId == cartItemId)
                ?? throw new KeyNotFoundException($"Cart item not found");

            item.Quantity = newQuantity;
            await _context.SaveChangesAsync();
        }

        public async Task RemoveFromCartAsync(string userId, int cartItemId)
        {
            var item = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.CartItemId == cartItemId)
                ?? throw new KeyNotFoundException();

            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        public async Task ClearCartAsync(string userId)
        {
            var items = await _context.CartItems.Where(c => c.UserId == userId).ToListAsync();
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetCartItemCountAsync(string userId)
        {
            return await _context.CartItems
                .Where(c => c.UserId == userId)
                .SumAsync(c => c.Quantity);
        }
        public async Task<List<CartItem>> GetCartItemsAsync(string userId)
        {
            return await _context.CartItems
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }
    }
}
