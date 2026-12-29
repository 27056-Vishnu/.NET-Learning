using ProductManagement.Models.Domain;

namespace ProductManagement.Models.DTOs
{
    public class QueryProductsResponse
    {
        public List<Product> Items { get; set; } = new();
        public string? ContinuationToken { get; set; }
    }
}
