using System.ComponentModel.DataAnnotations;

namespace FrontendWeb.Models
{
    public class RegisterViewModel
    {
        [Required]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$",
            ErrorMessage = "Invalid password format. Password must contain at least 8 characters, including one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string Password { get; set; }

        [Required]
        [Range(0, 1, ErrorMessage = "Must be 0 (User) or 1 (Admin)")]
        public UserRole Role { get; set; }

        public enum UserRole
        {
            [Display(Name = "User")]
            User = 0,

            [Display(Name = "Admin")]
            Admin = 1
        }
    }
}
