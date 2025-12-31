using System.Text.Json.Serialization;

namespace WeatherCast.Models
{
    public class OpenWeatherResponse
    {
        public string Name { get; set; } = String.Empty;
        public Sys Sys { get; set; }  = new Sys();
        public Main Main { get; set; } = new Main();
        public List<Weather> Weather { get; set; } = new List<Weather>();
        public required Wind Wind { get; set; } 
        public Rain rain { get; set; } = new Rain();
    }

    public class Sys
    {
        public  string Country { get; set; } = String.Empty;
        public long Sunrise { get; set; }
        public long Sunset { get; set; }
    }
    public class Main
    {
        public double temp { get; set; }
        public double feels_like { get; set; }
        public int humidity { get; set; }
    }

    public class Weather
    {
        public string main { get; set; } = String.Empty;
        public string description { get; set; } = String.Empty;
        public string icon { get; set; } = String.Empty;
    }
    public class Wind
    {
        public double speed { get; set; }
    }
    public class Rain
    {
        [JsonPropertyName("1h")]
        public double? OneHour { get; set; }
    }
}
