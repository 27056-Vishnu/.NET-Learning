using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.DateStore;
using ProductManagement.Domain.Adapter;
using ProductManagement.Domain.Port;
using ProductManagement.Models.DTOs;

namespace ProductManagement.Controllers
{
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("/v1/products/{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpPost("/v1/update-products")]
        public async Task<IActionResult> BulkUpdate([FromBody] List<UpdateProductRequest?> requests)
        {
            if (requests == null || requests.Count == 0)
            {
                return BadRequest("Product list cannot be empty.");
            }

            if (requests.Count > 100)
            {
                return BadRequest("Maximum 100 products per request.");
            }

            var result = await _productService.BulkUpdateProductsAsync(requests);

            if (result.Updated.Count > 0)
            {
                return Ok(result);
            }

            return UnprocessableEntity(result);
        }

        [HttpPost("/v1/products")]
        public async Task<IActionResult> BulkCreate([FromBody] List<CreateProductRequest> requests)
        {
            if (requests == null || requests.Count == 0)
            {
                return BadRequest("Product list cannot be empty.");
            }

            if (requests.Count > 100)
            {
                return BadRequest("Maximum 100 products per request.");
            }

            var result = await _productService.BulkCreateProductsAsync(requests);

            if (result.Failed.Count == 0)
            {
                return StatusCode(StatusCodes.Status201Created, result);
            }

            if (result.Created.Count > 0)
            {
                return Ok(result);
            }

            return UnprocessableEntity(result);
        }
    }
}
