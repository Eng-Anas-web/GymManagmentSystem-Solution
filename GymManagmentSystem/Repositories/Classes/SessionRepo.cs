using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.InterFaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace GymManagmentSystem.Repositories.Classes
{
    public class SessionRepo :GenericRepository<Session> , ISessionRepo
    {
       
             private readonly GymDbContext _dbContext;

        public SessionRepo(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Session>> GetAllSessionWithTrainer(Expression<Func<Session, bool>> predicate = null, CancellationToken ct = default)
        {
            IQueryable<Session> query =  _dbContext.Sessions.AsNoTracking().Include(t => t.Trainer);
            if(predicate is not null) query = query.Where(predicate);
            return await query.OrderBy(t => t.StartDate).ToListAsync(ct);
        }
    }
    }

