namespace OishiBite.Models.OrdersModels
{
    public class OrderConfirmationViewModel
    {

        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string ShippingAddress { get; set; }
        public string PaymentMethod { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemDetailViewModel> Items { get; set; }
    }
}
