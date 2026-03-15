using System.ComponentModel.DataAnnotations;
using BackendApi.Models;

namespace BackendApi.DTOs
{
    public class ShipmentCreateDTO
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Id must be a positive number.")]
        public int LockerId { get; set; }

        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required]
        [EnumDataType(typeof(ShipmentType), ErrorMessage = "An invalid value for ShipmentType.")]
        public ShipmentType Type { get; set; }

        [Required]
        [Range(0, 1000000, ErrorMessage = "Price should be between 0 and 1,000,000")]
        public decimal Price { get; set; }
    }

    public enum ShipmentType
    {
        Delivery = 0,
        Sending = 1
    }
}
