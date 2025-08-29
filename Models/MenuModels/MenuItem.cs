using OishiBite.Models.OrdersModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OishiBite.Models.Menu
{
    public class MenuItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int M_Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public string ImagePath { get; set; }

        [Required(ErrorMessage = "Please select a category.")]
        public int Mc_Id { get; set; }

        [ForeignKey("Mc_Id")]
        public virtual MenuCategory Category { get; set; }

        public int Sales { get; set; }
        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public double Rating { get; set; } = 0;
        public int ReviewCount { get; set; } = 0;

        [NotMapped]
        public double AverageRating => Reviews.Any() ? Reviews.Average(r => r.Rating) : 0;

        [NotMapped]
        public int TotalReviews => Reviews.Count;

        public ICollection<MenuReview> Reviews { get; set; } = new List<MenuReview>();
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    }
}
