using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.DateStore;
using ProductManagement.Domain;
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

        [HttpPost("/v1/query-products")]
        public async Task<IActionResult> QueryProducts([FromBody] QueryProductsRequest request)
        {
            if (request == null)
            {
                return BadRequest("A query request is required.");
            }

            if (request.Take < 1 || request.Take > 1000)
            {
                return BadRequest("Take must be between 1 and 1000.");
            }

            if (!string.Equals(request.OrderBy, "name", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(request.OrderBy, "family", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(request.OrderBy, "partNumber", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("OrderBy must be name, family, or partNumber.");
            }

            try
            {
                var products = await _productService.QueryProductsAsync(request);
                return Ok(products);
            }
            catch (InvalidContinuationTokenException)
            {
                return BadRequest("ContinuationToken is invalid or does not match the query.");
            }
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
