namespace OishiBite.Models.Menu
{
    public class MenuViewModel
    {
        public List<MenuCategory> Categories { get; set; }
        public string? FeaturedImage { get; set; }
        public List<MenuItem> PopularItems { get; set; }
        public string SelectedCategoryName { get; set; }
        public List<MenuItem> TrendingItems { get; set; }
        public List<MenuItem> RecommendedItems { get; set; }
        public List<MenuItem> AllItems { get; set; }
        // Pagination properties
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int TotalItems { get; set; } = 0;
        public int ItemsPerPage { get; set; } = 12;
        public int? SelectedCategoryId { get; set; }
        public string SearchQuery { get; set; } = string.Empty;

        // Pagination helper properties
        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
        public int StartItem => (CurrentPage - 1) * ItemsPerPage + 1;
        public int EndItem => Math.Min(CurrentPage * ItemsPerPage, TotalItems);

    }
}