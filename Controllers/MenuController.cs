using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OishiBite.Data;
using OishiBite.Models;
using OishiBite.Models.Menu;
using OishiBite.Models.MenuModels;

namespace OishiBite.Controllers
{
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Users> _userManager;
        private readonly ILogger<MenuController> _logger;
        private const int PageSize = 12; 

        public MenuController(ApplicationDbContext context, UserManager<Users> userManager, ILogger<MenuController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Menu(int page = 1)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var userId = user?.Id;

                var categories = await GetCategoriesAsync();

                var paginatedResult = await GetPaginatedMenuItemsAsync(page);

                var trendingItems = await GetTrendingItemsAsync();

                var recommendedItems = await GetRecommendedItemsAsync(userId);

                var viewModel = new MenuViewModel
                {
                    Categories = categories,
                    PopularItems = await GetPopularItemsAsync(), // Keep this for popular section
                    TrendingItems = trendingItems,
                    RecommendedItems = recommendedItems,
                    AllItems = paginatedResult.Items, // Paginated items
                    SelectedCategoryName = "All Items",
                    CurrentPage = page,
                    TotalPages = paginatedResult.TotalPages,
                    TotalItems = paginatedResult.TotalItems
                };

                return View("Menu", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading menu");
                TempData["Error"] = "Unable to load menu. Please try again.";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Category(string slug, int page = 1)
        {
            try
            {
                if (string.IsNullOrEmpty(slug))
                    return RedirectToAction("Menu");

                var user = await _userManager.GetUserAsync(User);
                var userId = user?.Id;

                var categories = await GetCategoriesAsync();
                var selectedCategory = categories.FirstOrDefault(c => c.Slug == slug);

                if (selectedCategory == null)
                {
                    TempData["Error"] = "Category not found.";
                    return RedirectToAction("Menu");
                }

                var paginatedResult = await GetPaginatedItemsByCategoryAsync(selectedCategory.Mc_Id, page);

                var trendingItems = await GetTrendingItemsAsync();

                var recommendedItems = await GetRecommendedItemsAsync(userId);

                var viewModel = new MenuViewModel
                {
                    Categories = categories,
                    PopularItems = await GetPopularItemsAsync(),
                    TrendingItems = trendingItems,
                    RecommendedItems = recommendedItems,
                    AllItems = paginatedResult.Items, 
                    SelectedCategoryName = selectedCategory.Name,
                    CurrentPage = page,
                    TotalPages = paginatedResult.TotalPages,
                    TotalItems = paginatedResult.TotalItems,
                    SelectedCategoryId = selectedCategory.Mc_Id
                };

                return View("Category", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading category: {Slug}", slug);
                TempData["Error"] = "Unable to load category. Please try again.";
                return RedirectToAction("Menu");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Search(string query, int page = 1)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                    return RedirectToAction("Menu");

                var user = await _userManager.GetUserAsync(User);
                var userId = user?.Id;

                var categories = await GetCategoriesAsync();

                var paginatedResult = await GetPaginatedSearchResultsAsync(query, page);

                var trendingItems = await GetTrendingItemsAsync();

                var recommendedItems = await GetRecommendedItemsAsync(userId);

                var viewModel = new MenuViewModel
                {
                    Categories = categories,
                    PopularItems = await GetPopularItemsAsync(),
                    TrendingItems = trendingItems,
                    RecommendedItems = recommendedItems,
                    AllItems = paginatedResult.Items, // Paginated search results
                    SelectedCategoryName = $"Search: '{query}'",
                    CurrentPage = page,
                    TotalPages = paginatedResult.TotalPages,
                    TotalItems = paginatedResult.TotalItems,
                    SearchQuery = query
                };

                return View("Menu", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching: {Query}", query);
                TempData["Error"] = "Search failed. Please try again.";
                return RedirectToAction("Menu");
            }
        }

       
        #region Helper Methods

        private async Task<List<MenuCategory>> GetCategoriesAsync()
        {
            var categories = await _context.MenuCategories
                .Include(c => c.MenuItems.Where(m => m.IsAvailable))
                .ToListAsync();

            foreach (var category in categories)
            {
                category.ItemCount = category.MenuItems.Count;
                if (string.IsNullOrEmpty(category.Slug))
                {
                    category.Slug = GenerateSlug(category.Name);
                }
            }

            return categories.OrderBy(c => c.Name).ToList();
        }

        // Get paginated menu items for all items
        private async Task<PaginatedResult<MenuItem>> GetPaginatedMenuItemsAsync(int page)
        {
            var query = _context.MenuItems
                .Where(m => m.IsAvailable)
                .Include(m => m.Category)
                .OrderByDescending(m => m.Rating)
                .ThenByDescending(m => m.ReviewCount)
                .ThenBy(m => m.Category.Name)
                .ThenBy(m => m.Name);

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            var items = await query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return new PaginatedResult<MenuItem>
            {
                Items = items,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalItems = totalItems
            };
        }

        // Get paginated items by category
        private async Task<PaginatedResult<MenuItem>> GetPaginatedItemsByCategoryAsync(int categoryId, int page)
        {
            var query = _context.MenuItems
                .Where(m => m.Mc_Id == categoryId && m.IsAvailable)
                .Include(m => m.Category)
                .OrderByDescending(m => m.Rating)
                .ThenBy(m => m.Name);

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            var items = await query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return new PaginatedResult<MenuItem>
            {
                Items = items,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalItems = totalItems
            };
        }

        // Get paginated search results
        private async Task<PaginatedResult<MenuItem>> GetPaginatedSearchResultsAsync(string query, int page)
        {
            var searchQuery = _context.MenuItems
                .Where(m => m.IsAvailable &&
                           (m.Name.Contains(query) ||
                            m.Category.Name.Contains(query)))
                .Include(m => m.Category)
                .OrderByDescending(m => m.Rating)
                .ThenBy(m => m.Name);

            var totalItems = await searchQuery.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            var items = await searchQuery
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return new PaginatedResult<MenuItem>
            {
                Items = items,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalItems = totalItems
            };
        }

        private async Task<List<MenuItem>> GetPopularItemsAsync()
        {
            return await _context.MenuItems
                .Where(m => m.IsAvailable)
                .Include(m => m.Category)
                .OrderByDescending(m => m.Rating)
                .ThenByDescending(m => m.ReviewCount)
                .Take(8) 
                .ToListAsync();
        }

        // Get trending items based on recent orders (last 30 days)
        private async Task<List<MenuItem>> GetTrendingItemsAsync()
        {
            try
            {
                var thirtyDaysAgo = DateTime.Now.AddDays(-30);

                var trendingIds = await _context.OrderItems
                    .Where(oi => oi.Order.OrderDate >= thirtyDaysAgo)
                    .GroupBy(oi => oi.M_Id)
                    .Select(g => new
                    {
                        MenuItemId = g.Key,
                        TotalQuantity = g.Sum(oi => oi.Quantity),
                        OrderCount = g.Count()
                    })
                    .OrderByDescending(g => g.TotalQuantity)
                    .ThenByDescending(g => g.OrderCount)
                    .Take(8)
                    .Select(g => g.MenuItemId)
                    .ToListAsync();

                if (!trendingIds.Any())
                {
                    return await _context.MenuItems
                        .Where(m => m.IsAvailable)
                        .Include(m => m.Category)
                        .OrderByDescending(m => m.Rating)
                        .ThenByDescending(m => m.ReviewCount)
                        .Take(8)
                        .ToListAsync();
                }

                var trendingItems = await _context.MenuItems
                    .Where(m => trendingIds.Contains(m.M_Id) && m.IsAvailable)
                    .Include(m => m.Category)
                    .ToListAsync();

                return trendingItems.OrderBy(m => trendingIds.IndexOf(m.M_Id)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error getting trending items, falling back to popular items");
                return await _context.MenuItems
                    .Where(m => m.IsAvailable)
                    .Include(m => m.Category)
                    .OrderByDescending(m => m.Rating)
                    .ThenByDescending(m => m.ReviewCount)
                    .Take(8)
                    .ToListAsync();
            }
        }

        private async Task<List<MenuItem>> GetRecommendedItemsAsync(string userId)
        {
            try
            {
                var categoryStats = await _context.OrderItems
                    .Where(oi => oi.Order.UserId == userId)
                    .GroupBy(oi => oi.MenuItem.Mc_Id)
                    .Select(g => new
                    {
                        CategoryId = g.Key,
                        TotalQuantity = g.Sum(oi => oi.Quantity)
                    })
                    .OrderByDescending(g => g.TotalQuantity) // Most-ordered category first
                    .ToListAsync();

                if (!categoryStats.Any())
                    return await GetDiversePopularItemsAsync(limit: 8);

                var topCategoryId = categoryStats.First().CategoryId;

                var previouslyOrderedIds = await _context.OrderItems
                    .Where(oi => oi.Order.UserId == userId)
                    .Select(oi => oi.M_Id)
                    .Distinct()
                    .ToListAsync();

                var recommendedItems = await _context.MenuItems
                    .Where(m => m.IsAvailable &&
                                m.Mc_Id == topCategoryId &&
                                !previouslyOrderedIds.Contains(m.M_Id))
                    .Include(m => m.Category)
                    .OrderByDescending(m => m.Rating)
                    .ThenByDescending(m => m.ReviewCount)
                    .Take(8)
                    .ToListAsync();

                if (recommendedItems.Count < 8)
                {
                    var extraItems = await _context.MenuItems
                        .Where(m => m.IsAvailable &&
                                    !recommendedItems.Select(r => r.M_Id).Contains(m.M_Id) &&
                                    !previouslyOrderedIds.Contains(m.M_Id))
                        .OrderByDescending(m => m.Rating)
                        .ThenByDescending(m => m.ReviewCount)
                        .Take(8 - recommendedItems.Count)
                        .ToListAsync();

                    recommendedItems.AddRange(extraItems);
                }

                return recommendedItems;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error generating recommendations for user {UserId}", userId);
                return await GetDiversePopularItemsAsync(limit: 8);
            }
        }

        // Get popular items from different categories for diversity
        private async Task<List<MenuItem>> GetDiversePopularItemsAsync(int limit = 8)
        {
            try
            {
                var diverseItems = await _context.MenuItems
                    .Where(m => m.IsAvailable)
                    .Include(m => m.Category)
                    .GroupBy(m => m.Mc_Id)
                    .SelectMany(g => g.OrderByDescending(m => m.Rating)
                                      .ThenByDescending(m => m.ReviewCount)
                                      .Take(2))
                    .Take(8)
                    .ToListAsync();

                return diverseItems;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error getting diverse popular items, falling back to simple popular items");
                return await _context.MenuItems
                    .Where(m => m.IsAvailable)
                    .Include(m => m.Category)
                    .OrderByDescending(m => m.Rating)
                    .ThenByDescending(m => m.ReviewCount)
                    .Take(8)
                    .ToListAsync();
            }
        }

        private static string GenerateSlug(string name)
        {
            if (string.IsNullOrEmpty(name))
                return string.Empty;

            return name.ToLower()
                      .Replace(" ", "-")
                      .Replace(",", "")
                      .Replace(".", "")
                      .Replace("'", "")
                      .Replace("\"", "")
                      .Replace("&", "and")
                      .Replace("(", "")
                      .Replace(")", "");
        }

        #endregion
    }

    public class PaginatedResult<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
    }
}