using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OishiBite.Models.Menu
{
    public class MenuCategory
    {
        [Key]
        public int Mc_Id { get; set; }
        public string Name { get; set; }
        [NotMapped]
        public string Slug { get; set; } = string.Empty;
        public string ImagePath { get; set; }
        public int ItemCount { get; set; }
        // Navigation property for related MenuItems
        public ICollection<MenuItem> MenuItems { get; set; }

        // Method to generate the slug
        public void GenerateSlug()
        {
            // Convert Name to a URL-friendly slug
            Slug = Name.ToLower().Replace(" ", "-").Replace(",", "").Replace(".", "");
        }
    }
}
