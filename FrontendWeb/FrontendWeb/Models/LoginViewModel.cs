using System.ComponentModel.DataAnnotations;

namespace FrontendWeb.Models
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$",
            ErrorMessage = "Invalid password format. Password must contain at least 8 characters, including one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string Password { get; set; }
    }

}
