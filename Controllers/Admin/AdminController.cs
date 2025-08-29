using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OishiBite.Data;
using OishiBite.Models;
using OishiBite.Models.Admin;
using OishiBite.Models.AdminModels;
using OishiBite.Models.Menu;
using OishiBite.Models.OrdersModels;
using OishiBite.Models.RecommendModels;


namespace OishiBite.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("Admin/[action]")]
    public class AdminController : Controller
    {
        private readonly UserManager<Users> _userManager;
        private readonly SignInManager<Users> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;


        public AdminController(
            UserManager<Users> userManager,
            SignInManager<Users> signInManager,
            ApplicationDbContext context,
            IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _webHostEnvironment = webHostEnvironment;

        }

        // Redirect from /Admin to /Admin/Dashboard
        [HttpGet("/Admin")]
        public IActionResult Index()
        {
            return RedirectToAction("Dashboard");
        }

        // GET: Admin/Dashboard
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var totalSales = await _context.Orders.SumAsync(o => o.TotalAmount);
            var totalOrders = await _context.Orders.CountAsync();
            var foodSold = await _context.OrderItems.SumAsync(oi => oi.Quantity);
            var newCustomers = await _userManager.Users.CountAsync(u => u.EmailConfirmed && u.Email != null);

            var cashPayments = await _context.Orders.CountAsync(o => o.PaymentMethod == "Cash");
            var onlinePayments = await _context.Orders.CountAsync(o => o.PaymentMethod == "Online");

            var topFoods = await _context.MenuItems
                .OrderByDescending(m => m.Sales)
                .Take(5)
                .Select(m => new TopFoodViewModel
                {
                    M_Id = m.M_Id,
                    Name = m.Name,
                    Sales = m.Sales
                }).ToListAsync();

            var viewModel = new DashboardViewModel
            {
                TotalSales = totalSales,
                TotalOrders = totalOrders,
                FoodSold = foodSold,
                NewCustomers = newCustomers,
                CashPayments = cashPayments,
                OnlinePayments = onlinePayments,
                TopFoods = topFoods
            };

            return View(viewModel);
        }

        // GET: Admin/AddMenu
        [HttpGet]
        public IActionResult AddMenu()
        {
            var model = new MenuItemViewModel
            {
                Categories = _context.MenuCategories
                    .Select(c => new SelectListItem
                    {
                        Text = c.Name,
                        Value = c.Mc_Id.ToString()
                    }).ToList(),

                ExistingImagePath = "/images/menu/default-menu-item.jpg"
            };

            return View("Menu/AddMenu", model);
        }

        // POST: Admin/AddMenu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMenu(MenuItemViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate dropdown before returning to view
                model.Categories = _context.MenuCategories
                    .Select(c => new SelectListItem
                    {
                        Text = c.Name,
                        Value = c.Mc_Id.ToString()
                    }).ToList();

                model.ExistingImagePath ??= "/images/menu/default-menu-item.jpg";

               return View("Menu/AddMenu", model);
            }

            string imagePath = model.ExistingImagePath;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var ext = Path.GetExtension(model.ImageFile.FileName).ToLower();
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif" };

                if (!allowed.Contains(ext))
                {
                    ModelState.AddModelError("ImageFile", "Only JPG, JPEG, PNG and GIF files are allowed.");
                    model.Categories = _context.MenuCategories
                        .Select(c => new SelectListItem { Text = c.Name, Value = c.Mc_Id.ToString() })
                        .ToList();
                    return View(model);
                }

                var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "menu");
                Directory.CreateDirectory(uploadPath);

                var fileName = Guid.NewGuid() + ext;
                var filePath = Path.Combine(uploadPath, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await model.ImageFile.CopyToAsync(stream);

                imagePath = "/images/menu/" + fileName;
            }

            var menuItem = new MenuItem
            {
                Name = model.Name,
                Price = model.Price,
                Mc_Id = model.Mc_Id,
                ImagePath = imagePath,
                CreatedAt = DateTime.UtcNow,
                IsAvailable = true,
                Sales = 0
            };

            _context.MenuItems.Add(menuItem);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Menu item added successfully!";
            return RedirectToAction("MenuList");
        }

        // GET: Admin/MenuList
        [HttpGet]
        public IActionResult MenuList()
        {
            var menuItems = _context.MenuItems.Include(m => m.Category).ToList();
            return View("Menu/List_Menu", menuItems);
        }

        // GET: Admin/EditMenu/{id}
        [HttpGet]
        public async Task<IActionResult> EditMenu(int id)
        {
            var menu = await _context.MenuItems.FindAsync(id);
            if (menu == null) return NotFound();

            var viewModel = new MenuItemViewModel
            {
                M_Id = menu.M_Id,
                Name = menu.Name,
                Price = menu.Price,
                Mc_Id = menu.Mc_Id,
                ExistingImagePath = menu.ImagePath,
                Categories = GetCategorySelectList()
            };

            return View("Menu/Edit_Menu", viewModel);
        }

        // POST: Admin/EditMenu/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMenu(MenuItemViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.Categories = GetCategorySelectList();
                return View("Menu/Edit_Menu", viewModel);
            }

            var menu = await _context.MenuItems.FindAsync(viewModel.M_Id);
            if (menu == null) return NotFound();

            menu.Name = viewModel.Name;
            menu.Price = viewModel.Price;
            menu.Mc_Id = viewModel.Mc_Id;

            if (viewModel.ImageFile != null)
            {
                var ext = Path.GetExtension(viewModel.ImageFile.FileName).ToLower();
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                if (allowed.Contains(ext))
                {
                    var fileName = Guid.NewGuid() + ext;
                    var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "menu");
                    Directory.CreateDirectory(uploadPath);

                    var filePath = Path.Combine(uploadPath, fileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    await viewModel.ImageFile.CopyToAsync(stream);

                    menu.ImagePath = "/images/menu/" + fileName;
                }
            }

            _context.MenuItems.Update(menu);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Menu item updated successfully!";
            return RedirectToAction("MenuList");
        }

        // ========== Helper: Load Category Select List ==========
        private List<SelectListItem> GetCategorySelectList()
        {
            return _context.MenuCategories
                .Select(c => new SelectListItem
                {
                    Value = c.Mc_Id.ToString(),
                    Text = c.Name
                })
                .ToList();
        }

        // POST: Admin/DeleteMenu/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            var menu = await _context.MenuItems.FindAsync(id);
            if (menu == null) return NotFound();

            _context.MenuItems.Remove(menu);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Menu item deleted successfully!";
            return RedirectToAction("MenuList");
        }

        // GET: Admin/CustomerList
        [HttpGet("Admin/CustomersList")]
        public async Task<IActionResult> Customers()
        {
            var users = await _userManager.Users.ToListAsync();

            var customers = users.Select(u => new CustomerInfoViewModel
            {
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.PhoneNumber,
                ShippingAddress = u.ShippingAddress
            }).ToList();

            return View("DashboardLists/CustomerList", customers);
        }




        // GET: Admin/SalesList
        [HttpGet]
        public async Task<IActionResult> SalesList()
        {
            var sales = await _context.Orders
                .Where(o => o.Status == OrderStatus.Completed || o.Status == OrderStatus.Delivered)
                .Include(o => o.User) // to get FullName
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View("DashboardLists/SalesList", sales);
        }
        // GET: Admin/FoodSoldList
        [HttpGet]
        public async Task<IActionResult> FoodSoldList()
        {
            var foodSoldDetails = await _context.OrderItems
                                        .Include(oi => oi.MenuItem)
                                        .ToListAsync();
            return View("DashboardLists/FoodSoldList", foodSoldDetails);
        }
        // GET: Admin/AllOrders
        [HttpGet]
        public async Task<IActionResult> AllOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View("DashboardLists/AllOrders", orders); // Adjust the view name if different
        }

        // POST: Admin/UpdateStatus
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int orderId, string newStatus)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
                return NotFound();

            order.Status = newStatus;

            if (newStatus == "Complete")
            {
                order.DeliveredDate = DateTime.Now;

                foreach (var item in order.OrderItems)
                {
                    var trending = await _context.Trendings.FirstOrDefaultAsync(t => t.M_Id == item.M_Id);
                    if (trending != null)
                    {
                        trending.OrderCount++;
                    }
                    else
                    {
                        _context.Trendings.Add(new Trendings
                        {
                            M_Id = item.M_Id,
                            OrderCount = 1,
                            TotalViews = 0,
                            TrendingScore = 0,
                            LastUpdated = DateTime.UtcNow
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Order status updated successfully!";
            return RedirectToAction(nameof(AllOrders));
        }
      

    }
}