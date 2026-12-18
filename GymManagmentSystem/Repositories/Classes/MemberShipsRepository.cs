using AspNetCoreGeneratedDocument;
using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.InterFaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Classes
{
    public class MemberShipsRepository:GenericRepository<Members> , IMemberShipsRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberShipsRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }



        public async Task<Members?> GetMembersWithCurrentOrUpcomingMemberShipsAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Include(mp => mp.MemberSubscriptions.Where(mp => mp.EndDate > now).OrderBy(mp => mp.StartDate).Take(1)).ThenInclude(mp => mp.Plain).FirstOrDefaultAsync(m => m.Id ==  memberId , ct);
        }
        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips.Where(m=> m.MembersId == memberId && m.EndDate > now).MaxAsync(m => (DateTime?)m.EndDate, ct);
        }


    }
}
