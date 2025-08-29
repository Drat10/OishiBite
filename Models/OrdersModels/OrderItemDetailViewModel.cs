namespace OishiBite.Models.OrdersModels
{
    public class OrderItemDetailViewModel
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }
        public decimal Total => Quantity * Price;
        public bool IsReviewedByUser { get; set; }
        public int M_Id { get; set; }
    }
}
