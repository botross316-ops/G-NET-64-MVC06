
 
using gymmanagement.DAL.Date.DbcontextS;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Repository.Interface;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Repository.Class
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Dbcontext_gym dbcontext_;

        private readonly Dictionary<string, object> Repository =
            new Dictionary<string, object>();

        public UnitOfWork(Dbcontext_gym dbcontext_)
        {
            this.dbcontext_ = dbcontext_;
            SessionRepository = new SessionRepository(dbcontext_);
        }

        public ISessionRepository SessionRepository { get; }

        public IGenericRepository<TEntity> GenericRepository<TEntity>()
            where TEntity : Base_Entity, new()
        {
            var typename = typeof(TEntity).Name;

            if (Repository.TryGetValue(typename, out object? value))
            {
                return (IGenericRepository<TEntity>)value;
            }

            var repository = new GenericRepository<TEntity>(dbcontext_);

            Repository.Add(typename, repository);

            return repository;
        }

         

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return dbcontext_.SaveChangesAsync(ct);
        }
    }
}
