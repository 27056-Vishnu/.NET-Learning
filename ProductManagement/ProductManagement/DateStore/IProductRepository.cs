using ProductManagement.Models.Domain;
using ProductManagement.Models.DTOs;

namespace ProductManagement.DateStore
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(string id);
        Task<QueryProductsPage> QueryProductsAsync(ProductQueryCriteria criteria);
        Task<Product> CreateAsync(Product product);
        Task<bool> UpdateAsync(string id, Product product);
        Task<ProductUpdateResult> UpdatePartialAsync(UpdateProductRequest request);
        Task<bool> DeleteAsync(string id);
        Task<BulkCreateProductResponse> BulkInsertAsync(IReadOnlyList<Product> products);
    }
}
