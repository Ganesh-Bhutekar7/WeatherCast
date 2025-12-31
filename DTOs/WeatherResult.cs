namespace WeatherCast.DTOs
{
    public class WeatherResult
    {
        public bool Success { get; set; }
        public string ErrorType { get; set; } = String.Empty;
        public WeatherDetailsDto Data { get; set; } = new WeatherDetailsDto();
    }
}
