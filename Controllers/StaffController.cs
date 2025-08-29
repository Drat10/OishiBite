using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OishiBite.Data;
using OishiBite.Models.OrdersModels;
using Microsoft.EntityFrameworkCore;
using OishiBite.Models.OrdersModels;
namespace OishiBite.Controllers
{
    [Authorize(Roles = "Staff, Admin")]
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StaffController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Staff/Orders
        // List all pending or in-progress orders for staff to manage
        // GET: /Staff/ViewOrder
        [HttpGet]
        public async Task<IActionResult> ViewOrder()
        {
            var orders = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .Where(o => o.Status != OrderStatus.Completed
                     && o.Status != OrderStatus.Delivered
                     && o.Status != OrderStatus.Cancelled)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

            return View("ViewOrder", orders); // explicitly specify view name
        }

        // GET: /Staff/OrderDetails/5
        [HttpGet]
        public async Task<IActionResult> OrderDetails(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return NotFound();

            return View(order); // defaults to Views/Staff/OrderDetails.cshtml
        }
        // Add this method to your StaffController.cs

        // POST: /Staff/ChangeOrderStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeOrderStatus(int id, string newStatus)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            // Validate the new status against available OrderStatus static values
            var validStatuses = new[] { OrderStatus.Pending, OrderStatus.InProgress, OrderStatus.Completed, OrderStatus.Delivered, OrderStatus.Cancelled };
            if (!validStatuses.Contains(newStatus))
            {
                TempData["ErrorMessage"] = "Invalid status selected.";
                return RedirectToAction(nameof(ViewOrder));
            }

            // Prevent changing completed orders
            if (order.Status == OrderStatus.Completed)
            {
                TempData["ErrorMessage"] = "Cannot change status of completed orders.";
                return RedirectToAction(nameof(ViewOrder));
            }

            // Prevent invalid status transitions if needed
            // You can add business logic here for valid transitions

            var oldStatus = order.Status;
            order.Status = newStatus;

            _context.Update(order);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Order #{order.OrderId} status changed from {oldStatus} to {newStatus}.";

            return RedirectToAction(nameof(ViewOrder));
        }

        // POST: /Staff/MarkAsCompleted/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsCompleted(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
                return NotFound();

            if (order.Status == OrderStatus.Completed)
            {
                TempData["Message"] = "Order is already marked as completed.";
                return RedirectToAction(nameof(OrderDetails), new { id });
            }

            order.Status = OrderStatus.Completed;

            _context.Update(order);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Order marked as completed.";
            return RedirectToAction(nameof(ViewOrder));
        }
    }

}
