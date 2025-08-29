using OishiBite.Models.Menu;

namespace OishiBite.Models.OrdersModels
{
    public class OrderDetailViewModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string DeliveryAddress { get; set; }
        public string ContactNumber { get; set; }
        public List<OrderItemDetailViewModel> MenuItems { get; set; }
    }
}
    