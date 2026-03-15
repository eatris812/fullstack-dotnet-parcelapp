using BackendApi.Models;

namespace BackendApi.DTOs
{
    public class LockerShipmentStatsDTO
    {
        public int LockerId { get; set; }
        public int SentCount { get; set; }
        public int PickedUpCount { get; set; }
    }
}