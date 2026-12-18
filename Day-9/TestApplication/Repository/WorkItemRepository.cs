using ItemManagement.Models.Domain;
using ItemManagement.Models.Enums;

namespace ItemManagement.Repository
{
    public class WorkItemRepository : IWorkItemRepository
    {
        private readonly List<WorkItem> _workItems;

        public WorkItemRepository()
        {
            _workItems = new(){
    new WorkItem
    {
        Id = 1,
        Title = "Complete Project Documentation",
        Description = "Prepare and finalize the project documentation.",
        Priority = 1,
        DueDate = new DateTime(2026, 12, 20),
        Status = WorkItemStatus.InProgress
    },
    new WorkItem
    {
        Id = 2,
        Title = "Fix Login Bug",
        Description = "Resolve the authentication issue on the login page.",
        Priority = 2,
        DueDate = new DateTime(2026, 12, 18),
        Status = WorkItemStatus.Pending
    },
    new WorkItem
    {
        Id = 3,
        Title = "Implement User Registration",
        Description = "Develop the user registration functionality.",
        Priority = 1,
        DueDate = new DateTime(2026, 12, 22),
        Status = WorkItemStatus.InProgress
    },
    new WorkItem
    {
        Id = 4,
        Title = "Update Dashboard UI",
        Description = "Improve dashboard layout and responsiveness.",
        Priority = 3,
        DueDate = new DateTime(2026, 12, 25),
        Status = WorkItemStatus.Pending
    },
    new WorkItem
    {
        Id = 5,
        Title = "Write Unit Tests",
        Description = "Create unit tests for the service layer.",
        Priority = 2,
        DueDate = new DateTime(2026, 12, 19),
        Status = WorkItemStatus.Completed
    },
    new WorkItem
    {
        Id = 6,
        Title = "Optimize Database Queries",
        Description = "Improve database query performance.",
        Priority = 1,
        DueDate = new DateTime(2026, 12, 28),
        Status = WorkItemStatus.Pending
    },
    new WorkItem
    {
        Id = 7,
        Title = "Implement Search Feature",
        Description = "Add search functionality to the work items module.",
        Priority = 2,
        DueDate = new DateTime(2026, 12, 23),
        Status = WorkItemStatus.InProgress
    },
    new WorkItem
    {
        Id = 8,
        Title = "Review Pull Requests",
        Description = "Review and approve pending developer pull requests.",
        Priority = 3,
        DueDate = new DateTime(2026, 12, 21),
        Status = WorkItemStatus.Pending
    },
    new WorkItem
    {
        Id = 9,
        Title = "Deploy Application",
        Description = "Deploy the latest application version to production.",
        Priority = 1,
        DueDate = new DateTime(2026, 12, 30),
        Status = WorkItemStatus.Pending
    },
    new WorkItem
    {
        Id = 10,
        Title = "Update API Documentation",
        Description = "Document all newly added API endpoints.",
        Priority = 2,
        DueDate = new DateTime(2026, 12, 17),
        Status = WorkItemStatus.Completed
    }
};

        }

        private int _nextId = 1;

        public List<WorkItem> GetAll()
        {
            return _workItems;
        }

        public WorkItem? GetById(int id)
        {
            return _workItems.FirstOrDefault(x => x.Id == id);
        }

        public WorkItem Add(WorkItem workItem)
        {
            workItem.Id = _nextId++;

            _workItems.Add(workItem);

            return workItem;
        }

        public bool Update(WorkItem workItem)
        {
            var existingItem = GetById(workItem.Id);

            if (existingItem == null)
                return false;

            existingItem.Title = workItem.Title;
            existingItem.Description = workItem.Description;
            existingItem.Priority = workItem.Priority;
            existingItem.DueDate = workItem.DueDate;

            return true;
        }

        public bool Delete(int id)
        {
            var item = GetById(id);

            if (item == null)
                return false;

            _workItems.Remove(item);

            return true;
        }
    }
}
