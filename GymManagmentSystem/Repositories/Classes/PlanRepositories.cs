using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.InterFaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositories.Classes
{
    public class PlanRepositories : IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepositories(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plain>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plains.AsNoTracking().ToListAsync(ct); 
        }

        public async Task<Plain?> GetPlainById(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plains.FindAsync([id], cancellationToken : ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0 ;
            }
        }
    }
}
