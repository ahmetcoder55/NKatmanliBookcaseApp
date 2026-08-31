using System.Linq.Expressions;
using KitaplikApp.Entities.Abstract;

namespace KitaplikApp.DataAccess.Abstract
{
    public interface IGenericRepository<TEntity> where TEntity:BaseEntity,IEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync();

        Task<TEntity> GetByIdAsync(int id);

        

        IQueryable<TEntity> GetByFilterAsync(Expression<Func<TEntity,bool>>expression);

        Task AddAsync(TEntity entity);

        void Delete(TEntity entity);

        void Update(TEntity entity);
    }
}