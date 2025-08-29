using System.ComponentModel.DataAnnotations;

namespace OishiBite.Models.RecommendModels
{
    public class Trendings
    {
        [Key]
        public int Tr_Id { get; set; }
        public int M_Id { get; set; }
        public int TotalViews { get; set; }
        public int OrderCount { get; set; }
        public double TrendingScore { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}
