using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace OishiBite.Models.AuthModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [Display(Name = "Full Name")]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(20, MinimumLength = 4)]
        public string? Username { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6)]
        public string? Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password")]
        [Display(Name = "Confirm Password")]
        public string? ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Country selection is required.")]
        public string? Country { get; set; }

        [Required(ErrorMessage = "Mobile number is required.")]
        [Phone]
        [Display(Name = "Mobile Number")]
        public string? MobileNumber { get; set; }

        [Required(ErrorMessage = "You must agree to the terms.")]
        [Display(Name = "Agree to Terms")]
        public bool AgreeTerms { get; set; }

        public List<SelectListItem>? CountryList { get; set; } = new();
    }
}
