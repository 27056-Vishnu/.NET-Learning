using ProductManagement.Models.DTOs;

namespace ProductManagement.Domain.Port
{
    public interface IProductService
    {
        Task<BulkCreateProductResponse> BulkCreateProductsAsync(List<CreateProductRequest> requests);
        Task<Product?> GetByIdAsync(string id);
    }
}
