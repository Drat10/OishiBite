using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OishiBite.Data;
using OishiBite.Models;
using OishiBite.Models.AdminModels;
using OishiBite.Models.CartModels;
using OishiBite.Models.MenuModels;
using OishiBite.Models.OrdersModels;
using OishiBite.Services;
using System.Text;

namespace OishiBite.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Users> _userManager;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OrderController> _logger;
        private readonly IMapper _mapper;
        private readonly IPaymentService _paymentService;

        public OrderController(
            ApplicationDbContext context,
            UserManager<Users> userManager,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<OrderController> logger,
            IMapper mapper, IPaymentService paymentService)
        {
            _context = context;
            _userManager = userManager;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
            _mapper = mapper;
            _paymentService = paymentService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cartItems = await _context.CartItems
                .Where(c => c.UserId == user.Id)
                .Include(c => c.MenuItem)
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["Error"] = "Cart is empty.";
                return RedirectToAction("Cart", "Cart");
            }

            model.CartItems = cartItems;
            var totalAmount = cartItems.Sum(i => i.Price * i.Quantity);
            model.TotalAmount = totalAmount;

            if (!ModelState.IsValid)
            {
               
                return View("Checkout", model);
            }

            try
            {
                // Khalti payment verification
                if (model.PaymentMethod == "Khalti")
                {
                    if (string.IsNullOrEmpty(model.KhaltiToken))
                    {
                        ModelState.AddModelError("", "Khalti payment token is missing.");
                        return View("Checkout", model);
                    }

                    var isPaymentVerified = await _paymentService.VerifyKhaltiPaymentAsync(model.KhaltiToken, totalAmount);
                    if (!isPaymentVerified)
                    {
                        ModelState.AddModelError("", "Payment verification failed. Please try again.");
                        return View("Checkout", model);
                    }
                }

                
                var order = new Order
                {
                    UserId = user.Id,
                    OrderDate = DateTime.Now,
                    TotalAmount = totalAmount,
                    PaymentMethod = model.PaymentMethod,
                    Status = OrderStatus.Pending,
                    ShippingAddress = model.ShippingAddress ?? user.ShippingAddress,
                    OrderItems = _mapper.Map<List<OrderItem>>(cartItems)
                };

                _context.Orders.Add(order);
                _context.CartItems.RemoveRange(cartItems);
                await _context.SaveChangesAsync();

                return RedirectToAction("OrderConfirmation", new { id = order.OrderId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while placing order");
                ModelState.AddModelError("", "An error occurred while placing your order. Please try again.");
                return View("Checkout", model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> OrderConfirmation(int id)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == user.Id);

                if (order == null)
                {
                    TempData["Error"] = "Order not found.";
                    return RedirectToAction("OrderList");
                }

                var viewModel = _mapper.Map<OrderConfirmationViewModel>(order);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order confirmation for order {OrderId}", id);
                TempData["Error"] = "An error occurred. Please try again.";
                return RedirectToAction("OrderList");
            }
        }

        public async Task<IActionResult> OrderList(int page = 1, string searchTerm = "", int pageSize = 10)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var query = _context.Orders
                    .Where(o => o.UserId == user.Id)
                    .Include(o => o.OrderItems)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(o => o.OrderId.ToString().Contains(searchTerm) ||
                                           o.Status.Contains(searchTerm));
                }

                var totalOrders = await query.CountAsync();
                var totalPages = (int)Math.Ceiling((double)totalOrders / pageSize);

                var orders = await query
                    .OrderByDescending(o => o.OrderDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var orderViewModels = _mapper.Map<List<OrderListItemViewModel>>(orders);

                var viewModel = new OrderListViewModel
                {
                    Orders = orderViewModels,
                    CurrentPage = page,
                    TotalPages = totalPages,
                    SearchTerm = searchTerm
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order list for user {UserId}", _userManager.GetUserId(User));
                TempData["Error"] = "An error occurred while loading your orders.";
                return View(new OrderListViewModel { Orders = new List<OrderListItemViewModel>() });
            }
        }

        public async Task<IActionResult> OrderDetails(int id)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    TempData["Error"] = "User not found.";
                    return RedirectToAction("OrderList");
                }

                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                    .Include(o => o.User)
                    .FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == user.Id);

                if (order == null)
                {
                    TempData["Error"] = "Order not found.";
                    return RedirectToAction("OrderList");
                }

                var viewModel = _mapper.Map<OrderDetailViewModel>(order);

                var menuItemIds = order.OrderItems.Select(oi => oi.M_Id).ToList();

                var reviewedItemIds = await _context.Reviews
                    .Where(r => r.UserId == user.Id && menuItemIds.Contains(r.M_Id))
                    .Select(r => r.M_Id)
                    .ToListAsync();
                foreach (var item in viewModel.MenuItems)
                {
                    item.IsReviewedByUser = reviewedItemIds.Contains(item.M_Id);
                }

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order details for order {OrderId}", id);
                TempData["Error"] = "An error occurred while loading order details.";
                return RedirectToAction("OrderList");
            }
        }


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminOrderList(int page = 1, string statusFilter = "", string searchTerm = "", int pageSize = 10)
        {
            try
            {
                var query = _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderItems)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(statusFilter))
                {
                    query = query.Where(o => o.Status == statusFilter);
                }

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(o => o.OrderId.ToString().Contains(searchTerm) ||
                                           o.User.FullName.Contains(searchTerm));
                }

                var totalOrders = await query.CountAsync();
                var totalPages = (int)Math.Ceiling((double)totalOrders / pageSize);

                var orders = await query
                    .OrderByDescending(o => o.OrderDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                // Use AutoMapper to map to view models
                var orderViewModels = _mapper.Map<List<AdminOrderListItemViewModel>>(orders);

                var viewModel = new AdminOrderListViewModel
                {
                    Orders = orderViewModels,
                    TotalOrders = totalOrders,
                    CurrentPage = page,
                    TotalPages = totalPages,
                    StatusFilter = statusFilter,
                    SearchTerm = searchTerm,
                    PageSize = pageSize
                };

                return View("~/Views/Admin/Orders/AdminOrderList.cshtml",viewModel);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving admin order list");
                TempData["Error"] = "An error occurred while loading orders.";
                return View(new AdminOrderListViewModel { Orders = new List<AdminOrderListItemViewModel>() });
            }
        }
        // GET: /Order/Checkout
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    return RedirectToAction("Login", "Account");

                var cartItems = await _context.CartItems
                    .Include(c => c.MenuItem)
                    .Where(c => c.UserId == user.Id)
                    .ToListAsync();

                if (!cartItems.Any())
                {
                    TempData["Error"] = "Your cart is empty. Please add items before checkout.";
                    return RedirectToAction("Cart", "Cart");
                }

                decimal total = cartItems.Sum(c => c.Price * c.Quantity);

                var model = new CheckoutViewModel
                {
                    UserId = user.Id,
                    FullName = user.FullName,
                    Phone = user.Phone,
                    ShippingAddress = user.ShippingAddress,
                    CartItems = cartItems,
                    TotalAmount = total,

                    PaymentMethods = new List<SelectListItem>
                {
                    new SelectListItem { Text = "Cash on Delivery", Value = "CashOnDelivery" },
                    new SelectListItem { Text = "Khalti (Online)", Value = "Khalti" }
                }
                };

                return View(model);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GET Checkout: {ex.Message}");
                TempData["Error"] = "Error loading checkout page.";
                return RedirectToAction("Cart", "Cart");
            }
        }

        // POST: /Order/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    return RedirectToAction("Login", "Account");

                var cartItems = await _context.CartItems
                    .Include(c => c.MenuItem)
                    .Where(c => c.UserId == user.Id)
                    .ToListAsync();

                if (!cartItems.Any())
                {
                    TempData["Error"] = "Cart is empty.";
                    return RedirectToAction("Cart", "Cart");
                }

                decimal total = cartItems.Sum(c => c.Price * c.Quantity);
                model.CartItems = cartItems;
                model.PaymentMethods = new List<SelectListItem>
            {
                new SelectListItem { Text = "Cash on Delivery", Value = "CashOnDelivery" },
                new SelectListItem { Text = "Khalti (Online)", Value = "Khalti" }
            };

                if (!ModelState.IsValid)
                    return View(model);

                user.Phone = model.Phone;
                user.ShippingAddress = model.ShippingAddress;
                await _userManager.UpdateAsync(user);

                if (model.PaymentMethod == "Khalti")
                {
                    var payload = new
                    {
                        return_url = Url.Action("KhaltiSuccess", "Order", null, Request.Scheme),
                        website_url = "https://localhost:7239/",
                        amount = (int)(total * 100),
                        purchase_order_id = Guid.NewGuid().ToString(),
                        purchase_order_name = "OishiBite Order",
                        customer_info = new
                        {
                            name = model.FullName ?? user.UserName,
                            email = model.CustomerEmail ?? user.Email,
                            phone = model.Phone
                        }
                    };

                    var jsonPayload = JsonConvert.SerializeObject(payload);
                    var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                    using var client = new HttpClient();
                    client.DefaultRequestHeaders.Add("Authorization", "key YOUR_KHALTI_SECRET_KEY");

                    var response = await client.PostAsync("https://khalti.com/api/v2/epayment/initiate/", content);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        dynamic json = JsonConvert.DeserializeObject(responseContent);
                        return Redirect((string)json.payment_url);
                    }
                    else
                    {
                        TempData["Error"] = "Khalti payment initiation failed.";
                        return View(model);
                    }
                }
                else if (model.PaymentMethod == "CashOnDelivery")
                {
                    var order = new Order
                    {
                        UserId = user.Id,
                        TotalAmount = total,
                        ShippingAddress = model.ShippingAddress,
                        PaymentMethod = "CashOnDelivery",
                        OrderDate = DateTime.Now,
                        Status = OrderStatus.Pending
                    };

                    _context.Orders.Add(order);
                    await _context.SaveChangesAsync();

                    foreach (var item in cartItems)
                    {
                        _context.OrderItems.Add(new OrderItem
                        {
                            OrderId = order.OrderId,
                            M_Id = item.M_Id,
                            Quantity = item.Quantity,
                            Price = item.Price
                        });
                    }

                    _context.CartItems.RemoveRange(cartItems);
                    await _context.SaveChangesAsync();

                    TempData["OrderSuccess"] = "Order placed successfully!";
                    return RedirectToAction("OrderConfirmation", "Order", new { id = order.OrderId });
                }

                TempData["Error"] = "Invalid payment method.";
                return View(model);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in POST Checkout: {ex.Message}");
                TempData["Error"] = "Error processing checkout.";
                return View(model);
            }
        }

        public IActionResult KhaltiSuccess()
        {
            TempData["OrderSuccess"] = "Khalti payment successful. Thank you for your order!";
            return RedirectToAction("OrderConfirmation");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminOrderDetails(int id)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                    .FirstOrDefaultAsync(o => o.OrderId == id);

                if (order == null)
                {
                    TempData["Error"] = "Order not found.";
                    return RedirectToAction("AdminOrderList");
                }

                // Use AutoMapper to map to view model
                var viewModel = _mapper.Map<AdminOrderDetailViewModel>(order);
                return View("~/Views/Admin/Orders/AdminOrderDetail.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving admin order details for order {OrderId}", id);
                TempData["Error"] = "An error occurred while loading order details.";
                return RedirectToAction("AdminOrderList");
            }
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string newStatus)
        {
            try
            {
                var order = await _context.Orders.FindAsync(orderId);
                if (order == null)
                {
                    return Json(new { success = false, message = "Order not found." });
                }

                // Validate status
                var validStatuses = new[] {
                    OrderStatus.Pending,
                    OrderStatus.InProgress,
                    OrderStatus.Completed,
                    OrderStatus.Delivered,
                    OrderStatus.Cancelled
                };

                if (!validStatuses.Contains(newStatus))
                {
                    return Json(new { success = false, message = "Invalid status." });
                }

                order.Status = newStatus;

                if (newStatus == OrderStatus.Delivered)
                {
                    order.DeliveredDate = DateTime.Now;
                }

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Order status updated successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order status for order {OrderId}", orderId);
                return Json(new { success = false, message = "An error occurred while updating the order status." });
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
            {
                return NotFound();
            }

            if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.InProgress)
            {
                TempData["Error"] = "This order cannot be cancelled.";
                return RedirectToAction("OrderDetails", new { id = orderId });
            }

            order.Status = OrderStatus.Cancelled;
            _context.Update(order);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Order cancelled successfully.";
            return RedirectToAction("OrderList", "Order");  
        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> SubmitReview(int menuItemId, int rating, string comment)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            try
            {
                var existingReview = await _context.Reviews
                    .FirstOrDefaultAsync(r => r.M_Id == menuItemId && r.UserId == user.Id);

                if (existingReview != null)
                {
                    
                    existingReview.Rating = rating;
                    existingReview.Comment = comment;
                    existingReview.CreatedAt = DateTime.UtcNow;  
                    TempData["Success"] = "Your review has been updated!";
                }
                else
                {
                    var newReview = new Review
                    {
                        M_Id = menuItemId,
                        Rating = rating,
                        Comment = comment,
                        UserId = user.Id,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Reviews.Add(newReview);
                    TempData["Success"] = "Thank you for your review!";
                }

                await _context.SaveChangesAsync();

                var menuItem = await _context.MenuItems
                    .Include(m => m.Reviews)  
                    .FirstOrDefaultAsync(m => m.M_Id == menuItemId);

                if (menuItem != null)
                {
                    var reviews = menuItem.Reviews.ToList();
                    menuItem.ReviewCount = reviews.Count;
                    menuItem.Rating = reviews.Any() ? Math.Round(reviews.Average(r => r.Rating), 1) : 0;

                    await _context.SaveChangesAsync();  
                }

                var orderWithItem = await _context.Orders
                    .Where(o => o.UserId == user.Id)
                    .Where(o => o.OrderItems.Any(oi => oi.M_Id == menuItemId))
                    .OrderByDescending(o => o.OrderDate)
                    .FirstOrDefaultAsync();

                if (orderWithItem != null)
                {
                    return RedirectToAction("OrderDetails", "Order", new { id = orderWithItem.OrderId });
                }
                else
                {
                    return RedirectToAction("OrderList", "Order");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting review for menu item {MenuItemId}", menuItemId);
                TempData["Error"] = "An error occurred while submitting your review.";
                return RedirectToAction("OrderList", "Order");
            }
        }

        public IActionResult ThankYou()
        {
            return View();
        }
    }
}