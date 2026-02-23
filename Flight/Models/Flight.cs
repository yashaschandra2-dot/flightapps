using System.ComponentModel.DataAnnotations;

namespace Flight.Models
{
    public class Flight
    {
        [Key]
        [Required]
        public string FlightNumber { get; set; } = "";

        [Required]
        public string From { get; set; } = "";

        [Required]
        public string To { get; set; } = "";

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [Range(1,10000)]
        public decimal Price { get; set; }

        public string Slug =>
            FlightNumber.ToLower().Replace(" ", "-");
    }
}