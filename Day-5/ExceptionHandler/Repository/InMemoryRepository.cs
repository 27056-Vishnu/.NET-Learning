using ExceptionHandler.Models.Domain;

namespace ExceptionHandler.Repository
{
    public class InMemoryRepository : IRepository
    {
        private readonly List<Item> _items = new()
        {
            new Item
            {
                Id = 1,
                Name = "Laptop",
                Quantity = 10,
                Description = "Dell Inspiron 15"
            },
            new Item
            {
                Id = 2,
                Name = "Mobile",
                Quantity = 25,
                Description = "Samsung Galaxy S24"
            },
            new Item
            {
                Id = 3,
                Name = "Keyboard",
                Quantity = 15,
                Description = "Mechanical RGB Keyboard"
            }
        };

        public List<Item> GetAll()
        {
            return _items;
        }

        public void Add(Item item)
        {
            _items.Add(item);
        }

        public Item? GetByID(int id)
        {
           return _items.FirstOrDefault(x => x.Id == id);
        }
    }
}
