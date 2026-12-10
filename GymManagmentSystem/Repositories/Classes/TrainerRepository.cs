using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.InterFaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Classes
{


    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Trainer?> GetTrainersWithCurrentOrUpcomingTrainerAsync(int TrainerId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Trainer.AsNoTracking().Include(t => t.Sessions).FirstOrDefaultAsync(t => t.Id == TrainerId, ct);
        }

    
        
    }
}
