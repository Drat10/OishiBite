using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OishiBite.Models.Menu
{
    public class MenuItemViewModel
    {
        public int M_Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [Required]
        [Range(0.01, 10000)]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Please select a category.")]
        public int Mc_Id { get; set; }

        public IFormFile? ImageFile { get; set; }

        public string? ExistingImagePath { get; set; } 

        public List<SelectListItem>? Categories { get; set; }
        public int ReviewCount { get; set; }
        public double Rating { get; set; }
    }
}
