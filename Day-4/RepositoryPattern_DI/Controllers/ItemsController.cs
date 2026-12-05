using Microsoft.AspNetCore.Mvc;
using RepositoryPattern_DI.Repository;

namespace RepositoryPattern_DI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly IRepository _repository;

        public ItemsController(IRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetItems()
        {
            var items = _repository.GetAll();

            return Ok(items);
        }
    }
}
