namespace ContactBook.Interfaces.Repositories
{
    public interface IBaseRepository<T> where T : class
    {
        List<T> GetAll();
        T? GetById(int id);
        void Add(T contact);
        void Update(T contact);
        void Delete(T contact);
        void SaveChanges();

    }
}
