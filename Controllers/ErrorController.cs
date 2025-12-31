using Microsoft.AspNetCore.Mvc;
using WeatherCast.Models;

namespace WeatherCast.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult NotFoundPage()
        {
            return View(new ErrorViewModel
            {
                Title = "City Not Found Bhai !",
                Message ="The city you are looking for does not exist. Please check the spelling and try again."
            });
        }

        public IActionResult NetworkError()
        {
            return View(new ErrorViewModel
            {
                Title ="Network Error !",
                Message = "There was a problem connecting to the weather service .please check you internet connection and try again."
            });
        }

        public IActionResult ServerError()
        {
            return View(new ErrorViewModel
            {
               Title ="Something Went Wrong !",
               Message ="An Unexpected error occurred while processing your request. Please try again later."
            });
        }
    }
}
