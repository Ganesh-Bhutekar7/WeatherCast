using System.Net.Http;
using WeatherCast.DTOs;
using WeatherCast.Models;
namespace WeatherCast.Services
{
    public class OpenWeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public OpenWeatherService(HttpClient httpClient, IConfiguration config )
        {
            _httpClient = httpClient;
            _config = config;
        }
        public async Task<WeatherResult> GetWeatherAsync(string city)
        {
            try
            {
                var apiKey = _config["OpenWeather:ApiKey"];
                var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";

                var response = await _httpClient.GetAsync(url);

                if(response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return new WeatherResult
                    {
                        Success = false,
                        ErrorType = "CityNotFound"
                    };
                }

                if(!response.IsSuccessStatusCode)
                {
                    return new WeatherResult { Success = false, ErrorType = "ApiError" };
                };

                var data = await response.Content.ReadFromJsonAsync<OpenWeatherResponse>();

                return new WeatherResult
                {
                    Success = true,
                    Data = MapToDto(data)
                };
                 
            }
            catch
            {
                return new WeatherResult { Success = false, ErrorType = "Network" };
            }
        }

        private WeatherDetailsDto MapToDto (OpenWeatherResponse? data)
        {
            var condition = data?.Weather[0];

            return new WeatherDetailsDto
            {
                City = data.Name,
                Country = data.Sys.Country,
                Temperature = data.Main.temp,
                FeelsLike = data.Main.feels_like,
                MainCondition = condition?.main ?? string.Empty,
                Description = condition?.description ?? string.Empty,
                Icon = condition?.icon ?? string.Empty,
                IsRaining = data?.rain?.OneHour.HasValue ?? false,
                RainLast1Hour = data?.rain?.OneHour,
                Humidity = data.Main.humidity,
                WindSpeed = data.Wind.speed,
                Sunrise = DateTimeOffset.FromUnixTimeSeconds(data.Sys.Sunrise).DateTime,
                Sunset = DateTimeOffset.FromUnixTimeSeconds(data.Sys.Sunset).DateTime.Date
            };
        }
    }
}
