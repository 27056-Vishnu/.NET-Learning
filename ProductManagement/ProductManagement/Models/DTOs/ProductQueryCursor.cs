namespace ProductManagement.Models.DTOs
{
    internal sealed class ProductQueryCursor
    {
        public ProductQueryCursor()
        {
        }

        public int Version { get; set; }
        public string? Name { get; set; }
        public string? Family { get; set; }
        public string? PartNumber { get; set; }
        public string OrderBy { get; set; } = string.Empty;
        public bool Descending { get; set; }
        public string? LastValue { get; set; }
        public string LastId { get; set; } = string.Empty;
    }
}
