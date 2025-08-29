using OishiBite.Models.OrdersModels;
using OishiBite.Models;

namespace OishiBite.Models.AdminModels
{
    public class AdminOrderDetailViewModel
    {
        public Order Order { get; set; }
        public Users User { get; set; }
        public List<OrderItem> Items { get; set; }

        public DateTime OrderDate => Order.OrderDate;
        public string OrderStatus => Order.Status;
        public decimal TotalAmount => Order.TotalAmount;

        public string Phone => User?.Phone;
        public string FullName => User?.FullName;
    }
}
