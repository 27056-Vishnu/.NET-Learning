namespace ProductManagement.Models.DTOs
{
    public class ProductQueryCriteria
    {
        public string? Name { get; set; }
        public string? Family { get; set; }
        public string? PartNumber { get; set; }
        public string OrderBy { get; set; } = "name";
        public bool Descending { get; set; }
        public int Take { get; set; }
        internal ProductQueryCursor? Cursor { get; set; }
    }
}
