using ItemManagement.Models.Domain;
using ItemManagement.Models.Enums;
using MongoDB.Driver;

namespace ItemManagement.Repository
{

    public class WorkItemRepository : IWorkItemRepository
    {
        private readonly IMongoCollection<WorkItem> _collection;

        public WorkItemRepository(IMongoCollection<WorkItem> collection)
        {
            _collection = collection;
        }

        public async Task<List<WorkItem>> GetAll()
        {
            return await _collection
                .Find(_ => true)
                .ToListAsync();
        }

        public async Task<WorkItem?> GetById(string id)
        {
            return await _collection
                .Find(x => x.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<WorkItem> Add(WorkItem workItem)
        {
            await _collection.InsertOneAsync(workItem);
            return workItem;
        }

        public async Task<bool> Update(WorkItem workItem)
        {
            var update = Builders<WorkItem>.Update
                .Set(x => x.Title, workItem.Title)
                .Set(x => x.Description, workItem.Description)
                .Set(x => x.Priority, workItem.Priority)
                .Set(x => x.DueDate, workItem.DueDate);

            var result = await _collection.UpdateOneAsync(
                x => x.Id == workItem.Id,
                update
            );

            return result.MatchedCount > 0;
        }

        public async Task<bool> Delete(string id)
        {
            var result = await _collection.DeleteOneAsync(
                x => x.Id == id
            );

            return result.DeletedCount > 0;
        }
    }

}



/*
 *    Sample data for testing purposes:  
 *      
 *      _workItems = new(){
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
 
 */