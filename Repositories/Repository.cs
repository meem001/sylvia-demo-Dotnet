using Demo.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Demo.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly HrisDbContext _context;
        private readonly DbSet<T> _table;

        public Repository(HrisDbContext context)
        {
            _context = context;
            _table = context.Set<T>();
        }

        // ✅ REQUIRED by IRepository<T>
        public IQueryable<T> Query()
        {
            return _table.AsQueryable();
        }

        public async Task<List<T>> GetAllAsync()
            => await _table.ToListAsync();

        public async Task<T?> GetByIdAsync(long id)
            => await _table.FindAsync(id);

        public async Task AddAsync(T entity)
            => await _table.AddAsync(entity);

        public void Update(T entity)
            => _table.Update(entity);

        public void Delete(T entity)
            => _table.Remove(entity);

        public async Task SaveAsync()
            => await _context.SaveChangesAsync();
    }
}
