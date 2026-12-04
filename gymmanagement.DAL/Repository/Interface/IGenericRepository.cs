
using gymmanagement.DAL.Date.Models;
using System.Linq.Expressions;

namespace gymmanagement.DAL.Repository.Interface
{
    public interface IGenericRepository<TEntity>
        where TEntity : Base_Entity, new()
    {
        Task<TEntity?> GetByIdAsync(int Id, CancellationToken ct = default);

        Task<IEnumerable<TEntity>> GetAllyAsync(
            bool tracking = false,
            CancellationToken ct = default);

        void Add(TEntity entity);

        void Update(TEntity entity);

        void Delete(TEntity entity);

        Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken ct = default);

        Task<TEntity?> FirstOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate,
            bool tracking = false,
            CancellationToken ct = default);

        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
    }
}
