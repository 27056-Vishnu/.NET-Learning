using System.ComponentModel.DataAnnotations;

namespace ItemManagement.Models.DTOs
{
    public class UpdateWorkItemDto
    {
        [Required]
        [MinLength(1)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Priority { get; set; }

        public DateTime DueDate { get; set; }
    }
}