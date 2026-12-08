using ExceptionHandler.Exceptions;
using ExceptionHandler.Models.Domain;
using ExceptionHandler.Repository;
using ExceptionHandler.Validatior;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http;

namespace ExceptionHandler.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private IRepository _repository;
        private int count = 1;

        public ItemsController(IRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        [ItemModel]
        public IActionResult GetItems()
        {
            var items = _repository.GetAll();

            return Ok(items);
        }

        [HttpGet]
        [Route("{id:int}")]
        public ActionResult<Item> GetById([FromRoute] int id)
        {
            var item = _repository.GetByID(id);

            if (item == null)
            {
                throw new RecordNotFoundException($"{ id }");
            }

            return Ok(item);
        }

        [HttpPost]
        public ActionResult<Item> Create(Item item)
        {
            item.Id = count + 1;
            _repository.Add(item);
            return CreatedAtAction(
                nameof(GetById),
                new { id = item.Id },
                item);
        }
    }
}
