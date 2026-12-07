using Microsoft.AspNetCore.Mvc;

namespace Logger.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoggerDemoController : ControllerBase
    {
        private readonly ILogger<LoggerDemoController> _logger;

        public LoggerDemoController(
            ILogger<LoggerDemoController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IEnumerable<WeatherForecast> Get()
        {
            _logger.LogInformation("Api called");
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55)
            })
            .ToArray();
        }
    }
}

/*
 * Order of the Logging 
 * Trace
 * Debug
 * info
 * warn
 * error
 * Critical
 */
