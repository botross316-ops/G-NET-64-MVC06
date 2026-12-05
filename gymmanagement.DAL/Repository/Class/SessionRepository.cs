using gymmanagement.DAL.Date.DbcontextS;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Repository.Class
{
    public class SessionRepository : GenericRepository<Session> ,ISessionRepository

    {
        private readonly Dbcontext_gym dbContext;

        public SessionRepository(Dbcontext_gym dbContext) : base(dbContext)
        { 
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategoryAsync(CancellationToken ct)
        {
            var query = dbContext.Sessions.AsNoTracking().Include(S => S.Category).Include(S => S.Trainer);

            return await query.ToListAsync(ct);
        }

        public async Task<int> GetCountOfBookedSlotsAsync(int sessionId, CancellationToken ct = default)
        {
            return await dbContext.Booking.AsNoTracking().CountAsync(b => b.SessionId == sessionId, ct);
        }

        public async Task<Session?> GetSessionByIdWithTrainerAndCategoryAsync(
     int sessionId,
     CancellationToken ct = default)
        {
            return await dbContext.Sessions
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .FirstOrDefaultAsync(s => s.Id == sessionId, ct);
        }
    }
}
