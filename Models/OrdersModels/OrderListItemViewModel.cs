namespace OishiBite.Models.OrdersModels
{
    public class OrderListItemViewModel
    {
        public int OrderId { get; set; }
        public string OrderDateFormatted { get; set; }
        public string DeliveredDateFormatted { get; set; }
        public string Status { get; set; }
        public int TotalItems { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
