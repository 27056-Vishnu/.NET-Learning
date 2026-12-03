using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HelloWorld.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HelloWorldController : ControllerBase
    {
        [HttpGet]
        public IActionResult SayHello()
        {
            string result = "Hello World";
            return Ok(result);
        }
        [HttpGet("user/{name}")]
        public IActionResult SayHello([FromRoute] string name)
        {
            string result = $"Hello {name}";
            return Ok(result);
        }
    }
}
