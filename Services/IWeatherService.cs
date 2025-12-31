using WeatherCast.DTOs;

namespace WeatherCast.Services
{
    public interface IWeatherService
    {
        Task<WeatherResult> GetWeatherAsync(string city);
    }
}
