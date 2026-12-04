
using gymmanagement.DAL.Date.DbcontextS;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace gymmanagement.DAL.Repository.Class
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity>
        where TEntity : Base_Entity, new()
    {
        private readonly Dbcontext_gym _DbContext;
        private readonly DbSet<TEntity> _Set;

        public GenericRepository(Dbcontext_gym dbcontext)
        {
            _DbContext = dbcontext;
            _Set = _DbContext.Set<TEntity>();
        }

        public void Add(TEntity entity)
        {
            _Set.Add(entity);
        }

        public void Update(TEntity entity)
        {
            _Set.Update(entity);
        }

        public void Delete(TEntity entity)
        {
            _Set.Remove(entity);
        }

        public async Task<TEntity?> GetByIdAsync(int Id, CancellationToken ct = default)
        {
            return await _Set.FindAsync(new object[] { Id }, ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllyAsync(
            bool tracking = false,
            CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _Set : _Set.AsNoTracking();

            return await query.ToListAsync(ct);
        }

        public Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken ct = default)
        {
            return _Set.AsNoTracking().AnyAsync(predicate, ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate,
            bool tracking = false,
            CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _Set : _Set.AsNoTracking();

            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(
            TEntity entity,
            CancellationToken ct = default)
        {
            _Set.Remove(entity);
            return await _DbContext.SaveChangesAsync(ct);
        }
    }
}
