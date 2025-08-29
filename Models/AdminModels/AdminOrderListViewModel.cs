namespace OishiBite.Models.AdminModels
{
    public class AdminOrderListViewModel
    {
        public List<AdminOrderListItemViewModel> Orders { get; set; } // Fixed: changed from AdminOrderListViewModel to AdminOrderListItemViewModel
        public int TotalOrders { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string StatusFilter { get; set; }
        public string SearchTerm { get; set; }
        public int PageSize { get; set; } = 10;

    }
}
