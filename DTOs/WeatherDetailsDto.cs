namespace WeatherCast.DTOs
{
    public class WeatherDetailsDto
    {
        public string City { get; set; } = String.Empty;
        public string Country { get; set; } = String.Empty;


        public double Temperature { get; set; }
        public double FeelsLike { get; set; }

        public string MainCondition { get; set; } = String.Empty;
        public string Description { get; set; } = String.Empty;
        public string Icon { get; set; } = String.Empty;

        public bool IsRaining { get; set; }
        public double? RainLast1Hour { get; set; }

        public int Humidity { get; set; }
        public double WindSpeed { get; set; }

        public DateTime Sunrise { get; set; }
        public DateTime Sunset { get; set; }
    }
}
