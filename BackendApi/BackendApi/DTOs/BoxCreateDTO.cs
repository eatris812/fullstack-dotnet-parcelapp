using System.ComponentModel.DataAnnotations;

namespace BackendApi.DTOs
{
    public class BoxCreateDTO
    {
        [Required]
        [RegularExpression(@"^[A-Za-z0-9\s\-]{3,50}$", ErrorMessage = "The name must contain between 3 and 50 characters: letters, numbers, spaces or hyphens.")]
        public string Name { get; set; }

        [Required]
        [Range(-90, 90, ErrorMessage = "Latitude should be in the range of -90 to 90.")]
        public double Latitude { get; set; }

        [Required]
        [Range(-180, 180, ErrorMessage = "Longitude must be in the range of -180 to 180.")]
        public double Longitude { get; set; }
    }
}
