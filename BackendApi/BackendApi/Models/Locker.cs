namespace BackendApi.Models
{
    public class Locker
    {
        public int Id { get; set; }

        public int BoxId { get; set; }

        public LockerState State { get; set; }

        public List<LockerStateHistory> History { get; set; } = new(); 
    }

    public enum LockerState
    {
        Empty = 0,
        ToPickUp = 1,
        ToSend = 2,
        Faulty = 3
    }
}
