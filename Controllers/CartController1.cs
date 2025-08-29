using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OishiBite.Models;
using OishiBite.Models.CartModels;
using OishiBite.Services;

namespace OishiBite.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartManager _cartManager;
        private readonly UserManager<Users> _userManager;

        public CartController(ICartManager cartManager, UserManager<Users> userManager)
        {
            _cartManager = cartManager;
            _userManager = userManager;
        }

        private string GetUserId() => _userManager.GetUserId(User)!;

        public async Task<IActionResult> Cart()
        {
            try
            {
                var userId = GetUserId();
                var items = await _cartManager.GetCartItemsAsync(userId);
                return View(new CartViewModel { Items = items });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading cart: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(AddToCartDto dto)
        {
            try
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrEmpty(userId))
                {
                    TempData["Error"] = "Please log in to add items to cart.";
                    return RedirectToAction("Login", "Account");
                }

                await _cartManager.AddToCartAsync(userId, dto.M_Id, dto.Quantity);

                TempData["CartSuccess"] = "Item added to cart successfully!";
                return RedirectToAction("Menu", "Menu");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error adding item to cart: " + ex.Message;
                return RedirectToAction("Menu", "Menu");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCartItems(CartViewModel model)
        {
            try
            {
                var userId = GetUserId();

                for (int i = 0; i < model.Items.Count; i++)
                {
                    var item = model.Items[i];
                    
                    var remove = Request.Form[$"Items[{i}].Remove"] == "true";

                    if (remove)
                    {
                        await _cartManager.RemoveFromCartAsync(userId, item.CartItemId);
                    }
                    else
                    {
                        await _cartManager.UpdateQuantityAsync(userId, item.CartItemId, item.Quantity);
                    }
                }

                TempData["CartSuccess"] = "Cart updated successfully!";
                return RedirectToAction("Cart");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error updating cart: " + ex.Message;
                return RedirectToAction("Cart");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearCart()
        {
            try
            {
                await _cartManager.ClearCartAsync(GetUserId());
                TempData["CartSuccess"] = "Cart cleared successfully!";
                return RedirectToAction("Cart");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error clearing cart: " + ex.Message;
                return RedirectToAction("Cart");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IncreaseQuantity(int cartItemId)
        {
            try
            {
                var userId = GetUserId();
                await _cartManager.IncreaseQuantityAsync(userId, cartItemId);
                TempData["CartSuccess"] = "Quantity increased!";
                return RedirectToAction("Cart");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error increasing quantity: " + ex.Message;
                return RedirectToAction("Cart");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DecreaseQuantity(int cartItemId)
        {
            try
            {
                var userId = GetUserId();
                await _cartManager.DecreaseQuantityAsync(userId, cartItemId);
                TempData["CartSuccess"] = "Quantity decreased!";
                return RedirectToAction("Cart");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error decreasing quantity: " + ex.Message;
                return RedirectToAction("Cart");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            try
            {
                var userId = GetUserId();
                await _cartManager.RemoveFromCartAsync(userId, cartItemId);
                TempData["CartSuccess"] = "Item removed from cart!";
                return RedirectToAction("Cart");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error removing item: " + ex.Message;
                return RedirectToAction("Cart");
            }
        }
    }
}