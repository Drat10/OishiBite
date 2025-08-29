namespace OishiBite.Models.OrdersModels
{
    public class OrderListViewModel
    {
        public List<OrderListItemViewModel> Orders { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string SearchTerm { get; set; }
    }
}
