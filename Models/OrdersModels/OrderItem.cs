using OishiBite.Models.Menu;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OishiBite.Models.OrdersModels
{
    public class OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }

        [Required]
        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Order Order { get; set; }

        [Required]
        public int M_Id { get; set; }
        [ForeignKey("M_Id")]
        public MenuItem MenuItem { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } // Snapshot of item name at time of order

        public string ImagePath { get; set; } // Snapshot of image path at time of order

        [Required]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; } // Price at time of order

        [NotMapped]
        public decimal Total => Quantity * Price;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}