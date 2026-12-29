namespace ProductManagement.Models.DTOs
{
    public class QueryProductsRequest
    {
        public string? Name { get; set; }
        public string? Family { get; set; }
        public string? PartNumber { get; set; }
        public string OrderBy { get; set; } = "name";
        public bool Descending { get; set; }
        public int Take { get; set; } = 1000;
        public string? ContinuationToken { get; set; }
    }
}
