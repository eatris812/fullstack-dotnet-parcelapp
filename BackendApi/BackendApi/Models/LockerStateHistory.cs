namespace BackendApi.Models
{
    public class LockerStateHistory
    {
        public int Id { get; set; }

        public int LockerId { get; set; }

        public LockerState State { get; set; }

        public DateTime ChangedAt { get; set; }
    }
}
