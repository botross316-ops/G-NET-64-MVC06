using gymmanagement.DAL.Date.Models;
using System.Threading;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Repository.Interface
{
    public interface IUnitOfWork
    {
        IGenericRepository<TEntity> GenericRepository<TEntity>()
            where TEntity : Base_Entity, new();

        Task<int> SaveChangesAsync(CancellationToken ct = default);

        ISessionRepository SessionRepository { get; }
    }
}