using OishiBite.Models.AdminModels;

namespace OishiBite.Models.Admin
{
    public class DashboardViewModel
    {
        // Models/DashboardViewModel.cs
        
            public decimal TotalSales { get; set; }
            public int TotalOrders { get; set; }
            public int FoodSold { get; set; }
            public int NewCustomers { get; set; }

            public List<TopFoodViewModel> TopFoods { get; set; } = new List<TopFoodViewModel>();
            public int CashPayments { get; set; }
            public int OnlinePayments { get; set; }
    }


}

