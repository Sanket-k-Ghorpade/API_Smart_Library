using API_Smart_Library.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Smart_Library.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "Forecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet]
        [Route("Employee/Gender/{Gender}/City/{CityId}")]
        public string GetEmployeesByGenderAndCity(string Gender, string CityId)
        {
            return $"Employee with Gender: {Gender} and CityID: {CityId} are...";
        }

        [HttpGet("OnlyAdmin")]
        [Authorize(Roles = nameof(Role.ADMIN))]
        public string AllowOnlyAdmin()
        {
            return "Only Admins are allowed to View this page";
        }


        [HttpGet("OnlyMember")]
        [Authorize(Roles = nameof(Role.MEMBER))]
        public string AllowOnlyMember()
        {
            return "Only Members are allowed to View this page";
        }

        [HttpGet("ExceptionDemo")]
        public string ExceptionDemo()
        {
            throw new Exception("Exception caught by GlobalExceptionHandler");
        }

    }
}
