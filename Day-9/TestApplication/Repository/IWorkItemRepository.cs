using ItemManagement.Models.Domain;

namespace ItemManagement.Repository
{
    public interface IWorkItemRepository
    {
        List<WorkItem> GetAll();

        WorkItem? GetById(int id);

        WorkItem Add(WorkItem workItem);

        bool Update(WorkItem workItem);

        bool Delete(int id);
    }
}