using System.Linq;

namespace Demo.Repositories
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query();

        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(long id);

        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task SaveAsync();
    }
}
