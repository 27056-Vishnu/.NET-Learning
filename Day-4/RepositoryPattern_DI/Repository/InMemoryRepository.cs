namespace RepositoryPattern_DI.Repository
{
    public class InMemoryRepository : IRepository
    {
        private readonly List<string> _items = new(){
        "Laptop",
        "Mobile",
        "Keyboard"};

        public List<string> GetAll()
        {
            return _items;
        }

        public void Add(string item)
        {
            _items.Add(item);
        }
    }
}
