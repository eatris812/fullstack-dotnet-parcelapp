namespace FrontendWeb.Models
{

    public class LockerViewModel
    {
        public int Id { get; set; }
        public int BoxId { get; set; }
        public int State { get; set; }

        public string StateText => State switch
        {
            0 => "Empty",
            1 => "Awaiting Pickup",
            2 => "Awaiting Dispatch",
            3 => "Broken",
            _ => "Unknown"
        };
    }



}
