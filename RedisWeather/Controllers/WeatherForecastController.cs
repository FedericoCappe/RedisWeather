using DAL;
using Microsoft.AspNetCore.Mvc;

namespace RedisCommunication.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IWheatherForecastedisRepo _repository;
        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, IWheatherForecastedisRepo repo)
        {
            _logger = logger;
            _repository = repo;
        }

        [HttpGet(Name = "GetWeatherForecast/{location}")]
        public IEnumerable<WeatherForecast> Get(string location)
        {
           return _repository.GetWeatherForecastAsync(location).Result;
        }
    }
}
