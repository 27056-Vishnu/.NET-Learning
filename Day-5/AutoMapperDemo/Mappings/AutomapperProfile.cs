using AutoMapper;
using AutoMapperDemo.Model.Domain;
using AutoMapperDemo.Model.DTOs;

namespace AutoMapperDemo.Mappings
{
    public class AutomapperProfile : Profile
    {
        public AutomapperProfile()
        {
            CreateMap<WeatherForecast, WeatherDTO>().ReverseMap();
        }
    }
}
