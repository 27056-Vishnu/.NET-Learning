using System.ComponentModel.DataAnnotations;

namespace ExceptionHandler.Models.DTOs
{
    public class ItemDTO
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MinLength(5, ErrorMessage = "Minimum length should be 5")]
        public string Name { get; set; }

        [Required]
        [Range(0, 200, ErrorMessage = "Quantity should between 0 to 200")]
        public int Quantity { get; set; }

        public string? Description { get; set; }
    }
}
