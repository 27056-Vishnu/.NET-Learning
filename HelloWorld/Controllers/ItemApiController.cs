using HelloWorld.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HelloWorld.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private static readonly List<Item> Items = 
        [
        new Item { Id = 1, Name = "Laptop" },
        new Item { Id = 2, Name = "Mouse" }
        ];

        [HttpGet]
        public ActionResult<IEnumerable<Item>> GetAll()
        {
            return Ok(Items);
        }

        [HttpGet]
        [Route("{id:int}")]
        public ActionResult<Item> GetById([FromRoute] int id)
        {
            var item = Items.FirstOrDefault(x => x.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }

        [HttpPost]
        public ActionResult<Item> Create(Item item)
        {
            item.Id = Items.Count + 1;
            Items.Add(item);
            return CreatedAtAction(
                nameof(GetById),
                new { id = item.Id },
                item);
        }
    }
}
