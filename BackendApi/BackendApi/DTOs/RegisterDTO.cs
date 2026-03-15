using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using BackendApi.Models;

namespace BackendApi.DTOs
{
    public class RegisterDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$", ErrorMessage = "Invalid password format")]
        public string Password { get; set; }

        [Required]
        [EnumDataType(typeof(UserRole), ErrorMessage = "Must be 0 (User) or 1 (Admin)")]
        public UserRole Role { get; set; }
    }
}