namespace ProductManagement.Models.DTOs
{
    public class UpdatedProductResult
    {
        public int Index { get; set; }
        public string Id { get; set; } = string.Empty;
    }

    public class FailedProductUpdateResult
    {
        public int Index { get; set; }
        public string? Id { get; set; }
        public string Error { get; set; } = string.Empty;
    }

    public class BulkUpdateProductResponse
    {
        public List<UpdatedProductResult> Updated { get; set; } = new();
        public List<FailedProductUpdateResult> Failed { get; set; } = new();
    }
}
