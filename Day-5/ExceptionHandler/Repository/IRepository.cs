using ExceptionHandler.Models.Domain;

namespace ExceptionHandler.Repository
{

    public interface IRepository
    {
        List<Item> GetAll();

        void Add(Item item);
        public Item? GetByID(int id);
    }
}
