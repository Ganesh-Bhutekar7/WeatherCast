using System.ComponentModel.DataAnnotations;

namespace WeatherCast.Models
{
    public class WeatherSearchViewModel
    {
        [Required(ErrorMessage="City name is required")]
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-Z\s]+$",ErrorMessage="Only letters Allowed")]
        public string City { get; set; } = String.Empty;


    }
}
