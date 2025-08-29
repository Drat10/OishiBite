using OishiBite.Models.Menu;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OishiBite.Models.MenuModels
{

    public class Review
    {
        [Key]
        public int ReviewId { get; set; }
        public int M_Id { get; set; }
        [ForeignKey("M_Id")]
        public MenuItem MenuItem { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string Comment { get; set; }

        public string UserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
 }
