using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.InterFaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Classes
{
    public class MemberShipsRepository: IMemberShipsRepository
    {
        
        private readonly GymDbContext _dbContext;

        public MemberShipsRepository(GymDbContext dbContext)
        {
            
            _dbContext = dbContext;
        }

        public async Task<Members?> FirstOrDefault(Expression<Func<Members, bool>> predicat, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Members> query = tracking ? _dbContext.Members : _dbContext.Members.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicat, ct);
        }

        public async Task<IEnumerable<Members>> GetAllAsync(CancellationToken ct)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Members?> GetMemberWithCurrentOrUpcomingMemberShipsAsync(int memberId, DateTime now, CancellationToken ct)
        {
            return await _dbContext.Members.AsNoTracking().Include(m => m.GetMemberShips.Where(mp => mp.EndDate > now).OrderBy(mp => mp.StartDate).Take(1)).ThenInclude(mp => mp.Plain).FirstOrDefaultAsync(m => m.Id == memberId, ct);
        }
    }
}
