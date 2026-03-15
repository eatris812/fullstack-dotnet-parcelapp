namespace FrontendWeb.Models
{
    public class ShipmentViewModel
    {
        public int Id { get; set; }
        public int LockerId { get; set; }
        public string CustomerEmail { get; set; }
        public DateTime InsertedAt { get; set; }
        public DateTime? PickedUpAt { get; set; }
        public int Type { get; set; }
        public double Price { get; set; }

        public string TypeText
        {
            get
            {
                if (Type == 0)
                {
                    return "Delivery";
                }
                else if (Type == 1)
                {
                    return "Sending";
                }
                else
                {
                    return "Unknown";
                }
            }
        }

    }
}
