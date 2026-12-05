namespace RepositoryPattern_DI.Repository
{
    public interface IRepository
    {
        List<string> GetAll();

        void Add(string item);
    }
}
