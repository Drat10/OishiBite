namespace OishiBite.Models.OrdersModels
{
    public class OrderItemViewModel
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
        public string ImagePath { get; set; }
    }
}
