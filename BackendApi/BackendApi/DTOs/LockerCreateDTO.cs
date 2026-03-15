using System.ComponentModel.DataAnnotations;
using BackendApi.Models;

namespace BackendApi.DTOs
{
    public class LockerCreateDTO
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Id must be a positive number.")]
        public int BoxId { get; set; }

        [Required]
        [EnumDataType(typeof(LockerState), ErrorMessage = "An invalid value for State.")]
        public LockerState State { get; set; }
    }
}
