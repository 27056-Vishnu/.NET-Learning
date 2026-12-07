using AutoMapper;
using AutoMapperDemo.Mappings;
using AutoMapperDemo.Model.Domain;
using Microsoft.AspNetCore.Mvc;

namespace AutoMapperDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private IMapper _mapper;
        public WeatherForecastController(IMapper mapper)
        {
            mapper = mapper;
        }


        [HttpGet]
        public IEnumerable<WeatherForecast> Get()
        {
            // using the Automapper
            // _mapper.Map<destination>(sourse);
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55)
            })
            .ToArray();
        }
    }
}
