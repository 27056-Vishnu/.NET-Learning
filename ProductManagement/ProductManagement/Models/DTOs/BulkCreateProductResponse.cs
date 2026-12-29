namespace ProductManagement.Models.DTOs
{
    public class CreatedProductResult
    {
        public int Index { get; set; }
        public string? Id { get; set; }
        public string PartNumber { get; set; } = string.Empty;
    }
    public class FailedProductResult
    {
        public int Index { get; set; }
        public string? PartNumber { get; set; }
        public string Error { get; set; } = string.Empty;
    }

    public class BulkCreateProductResponse
    {
        public List<CreatedProductResult> Created { get; set; } = new();
        public List<FailedProductResult> Failed { get; set; } = new();
    }
}
