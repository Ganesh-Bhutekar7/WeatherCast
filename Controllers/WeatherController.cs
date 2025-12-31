using Microsoft.AspNetCore.Mvc;
using WeatherCast.Models;
using WeatherCast.Services;

namespace WeatherCast.Controllers
{
    public class WeatherController : Controller
    {
        private readonly IWeatherService _service;

        private const string DefaultCity = "Pune";
        public WeatherController(IWeatherService service)
        {
            _service = service;
        }

        [HttpGet]
         public async Task<IActionResult> Index()
        {
            var model = new WeatherSearchViewModel
            {
                City = DefaultCity
            };
            var result = await _service.GetWeatherAsync(DefaultCity);
            if(result.Success)
            {
                ViewBag.Weather = result.Data;
            }
            else if (!result.Success)
            {
                return result.ErrorType switch
                {
                    "NotFound" => RedirectToAction("NotFoundPage", "Error"),
                    "Network" => RedirectToAction("NetworkError", "Error"),
                    _ => RedirectToAction("ServerError", "Error")
                };
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(WeatherSearchViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _service.GetWeatherAsync(model.City);

            if(!result.Success)
            {
                return result.ErrorType switch
                {
                    "NotFound" => RedirectToAction("NotFoundPage", "Error"),
                    "Network" => RedirectToAction("NetworkError", "Error"),
                    _ => RedirectToAction("ServerError", "Error")
                };
            }         
            ViewBag.Weather = result.Data;
            return View(model);
        }

        public IActionResult About()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
    }
}
