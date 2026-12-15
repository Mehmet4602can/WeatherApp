using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WatherApp.Business;
using WatherApp.Entity.RequestAPÝ;
using WatherApp.Models;

namespace WatherApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly MotorAdviceService _motorAdvice;
        private readonly ILogger<HomeController> _logger;
        private readonly WeatherService _weatherService;
        private readonly IConfiguration _configuration;
        public HomeController(ILogger<HomeController> logger, WeatherService weatherService, MotorAdviceService motorAdvice, IConfiguration configuration)
        {
            _logger = logger;
            _weatherService = weatherService;
            _motorAdvice = motorAdvice;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            // API anahtari koda yazilmaz; user-secrets veya ortam degiskeninden okunur (README'ye bak)
            var apiKey = _configuration["OpenWeather:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                ViewBag.ErrorMessage = "OpenWeather API anahtari ayarlanmamis. README'deki kurulum adimlarina bak.";
                return View("Error");
            }

            var request = new OpenWeatherRequest
            {
                City = _configuration["OpenWeather:City"] ?? "Kahramanmaras",
                ApiKey = apiKey,
                Units = "metric",
                Language = "tr",
            };
            var response = await _weatherService.GetWeatherDataAsync(request);
            if(response.Success)
            {
                var advice = _motorAdvice.GetAdvice(response.Data);
                ViewBag.Advice = advice;
                return View(response.Data);
            }
            else
            {
                ViewBag.ErrorMessage = response.Message;
                return View("Error");
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
