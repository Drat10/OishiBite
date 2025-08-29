using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace OishiBite.Models.AuthModels
{
    public class LoginViewModel
    {
        public class InputModel
        {
            [Required]
            public string? Username { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string? Password { get; set; }

            public bool RememberMe { get; set; }
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();
    }
}
