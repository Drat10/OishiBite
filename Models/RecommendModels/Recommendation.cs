using System.ComponentModel.DataAnnotations;

namespace OishiBite.Models.RecommendModels
{
    public class Recommendation
    {
        [Key]
        public int Re_Id { get; set; }
        public string UserID { get; set; }
        public int M_Id { get; set; }
        public string Type { get; set; }  // e.g., "AddToCart"
        public int V_Count { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsOrdered { get; set; }
    }
}
