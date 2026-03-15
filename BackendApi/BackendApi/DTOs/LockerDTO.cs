using BackendApi.Models;

namespace BackendApi.DTOs
{
    public class LockerDTO
    {
        public int Id { get; set; }
        public int BoxId { get; set; }
        public LockerState State { get; set; }
    }
}
