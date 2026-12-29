using ItemManagement.Models.Domain;

namespace ItemManagement.Repository
{    public interface IWorkItemRepository
    {
        Task<List<WorkItem>> GetAll();

        Task<WorkItem?> GetById(string id);

        Task<WorkItem> Add(WorkItem workItem);

        Task<bool> Update(WorkItem workItem);

        Task<bool> Delete(string id);
    }

}