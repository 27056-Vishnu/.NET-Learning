using DependencyInjection.Service;
using Microsoft.AspNetCore.Mvc;

namespace DependencyInjection.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderSrvice;

        public OrdersController(OrderService orderService)
        {
            _orderSrvice = orderService;
        }

        [HttpGet]
        public IEnumerable<Orders> Get()
        {

            //Use the Order service
            this._orderSrvice.CreateOrder();


            return Enumerable.Range(1, 5).Select(index => new Orders
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
            }).ToArray();
        }
    }
}
