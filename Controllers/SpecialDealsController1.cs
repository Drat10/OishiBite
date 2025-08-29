using Microsoft.AspNetCore.Mvc;
using OishiBite.Models;

namespace OishiBite.Controllers
{
    public class SpecialDealsController1 : Controller
    {
        public IActionResult Index()
        {
            var deals = GetSpecialDeals();
            return View(deals); // Returns Views/SpecialDeals/Index.cshtml
        }

        private List<SpecialDeal> GetSpecialDeals()
        {
            return new List<SpecialDeal>
        {
            new SpecialDeal
            {
                Id = 1,
                ImagePath = "~/images/menu/menu-2.jpg",
                ItemName = "Chowmein",
                DiscountPercentage = 15,
                DaysRemaining = 6,
                DealLink = "/Order/1"
            },
            // More deals...
        };
        }
    }
}
