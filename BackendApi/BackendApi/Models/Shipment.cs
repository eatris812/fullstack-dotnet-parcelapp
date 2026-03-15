namespace BackendApi.Models
{
    public class Shipment
    {
        public int Id { get; set; }

        public int LockerId { get; set; }

        public string CustomerEmail { get; set; } = string.Empty;

        public DateTime InsertedAt { get; set; }

        public DateTime? PickedUpAt { get; set; } 

        public ShipmentType Type { get; set; }

        public decimal Price { get; set; }
    }

    public enum ShipmentType
    {
        Delivery = 0, 
        Sending = 1 
    }
}
