using ItemManagement.Models.Enums;

namespace ItemManagement.Models.Domain
{
    public class WorkItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int Priority { get; set; }

        public DateTime DueDate { get; set; }

        public WorkItemStatus Status { get; set; }
    }
}

