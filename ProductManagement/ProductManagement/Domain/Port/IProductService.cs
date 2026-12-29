using ProductManagement.Models.DTOs;

namespace ProductManagement.Domain.Port
{
    public interface IProductService
    {
        Task<BulkCreateProductResponse> BulkCreateProductsAsync(List<CreateProductRequest> requests);
        Task<BulkUpdateProductResponse> BulkUpdateProductsAsync(List<UpdateProductRequest?> requests);
        Task<Product?> GetByIdAsync(string id);
        Task<QueryProductsResponse> QueryProductsAsync(QueryProductsRequest request);
    }
}
