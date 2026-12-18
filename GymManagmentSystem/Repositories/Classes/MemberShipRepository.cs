using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.InterFaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Classes
{
    public class MemberShipRepository :GenericRepository<MemberShip> , IMemberShips
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext):base(dbContext)
        {
           _dbContext = dbContext;
        }

        public async Task<List<MemberShip>> GetAllMemberShipWithMemberAndPlan(Expression<Func<MemberShip, bool>> predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.MemberShips.AsNoTracking().Include(m => m.Plain).Include(m => m.Member);
            if(predicate is not null) query = query.Where(predicate);
            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

     
    }
}
