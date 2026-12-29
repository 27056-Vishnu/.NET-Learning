namespace ProductManagement.Models.DTOs
{
    public class UpdateProductRequest
    {
        public string Id { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? PartNumber { get; set; }
        public string? Family { get; set; }
        public List<string>? Keywords { get; set; }
        public Dictionary<string, string>? Properties { get; set; }
        public string? Workspace { get; set; }
        public bool Replace { get; set; }
    }
}
