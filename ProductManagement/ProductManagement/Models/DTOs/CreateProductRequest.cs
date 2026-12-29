using System.ComponentModel.DataAnnotations;
namespace ProductManagement.Models.DTOs
{

    public class CreateProductRequest
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string PartNumber { get; set; } = string.Empty;

        public string? Family { get; set; }

        public List<string> Keywords { get; set; } = new();

        public Dictionary<string, string> Properties { get; set; } = new();

        public string? Workspace { get; set; }
    }
}
