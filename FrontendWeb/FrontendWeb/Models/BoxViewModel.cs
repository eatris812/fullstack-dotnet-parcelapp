using System.ComponentModel.DataAnnotations;

namespace FrontendWeb.Models
{
    public class BoxViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

    }
}
