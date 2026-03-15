
namespace FrontendWeb.Models
{
    public class LockerCombinedViewModel
    {
        public List<LockerViewModel> Lockers { get; set; }
        public List<LockerHistory> HistoryData { get; set; }
        public int? HistoryLockerId { get; set; }
        public int? SearchId { get; set; }
        public int UserRole { get; set; }
    }
}
