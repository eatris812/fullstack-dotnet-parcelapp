using System.ComponentModel.DataAnnotations;

namespace BackendApi.DTOs
{
    public class BoxDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
