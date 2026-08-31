using System.Linq.Expressions;
using KitaplikApp.DataAccess.Abstract;
using KitaplikApp.Entities.Abstract;
using Microsoft.EntityFrameworkCore;

namespace KitaplikApp.DataAccess.Concrete
{
    public class GenericRepository<TEntity, TContext> : IGenericRepository<TEntity>
    where TEntity : BaseEntity, IEntity
    where TContext : DbContext
    {
        //Dependency Injection

        protected readonly TContext _context;

        public GenericRepository(TContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TEntity entity)
        {
            await _context.Set<TEntity>().AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            
                return await _context.Set<TEntity>().ToListAsync();
            
            
        }

        public IQueryable<TEntity> GetByFilterAsync(Expression<Func<TEntity, bool>> filter)
        {
            return _context.Set<TEntity>().Where(filter);
        }

        public async Task<TEntity> GetByIdAsync(int id)
        {
            return await _context.Set<TEntity>().FindAsync(id);
        }

        public void Update(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
        }
    }
}