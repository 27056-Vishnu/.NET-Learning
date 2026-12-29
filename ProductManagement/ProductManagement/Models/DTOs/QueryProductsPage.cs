namespace ProductManagement.Models.DTOs
{
    public class QueryProductsPage
    {
        public List<Product> Items { get; set; } = new();
        public bool HasMore { get; set; }
    }
}
