using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.InterFaces
{
    public interface ITrainerRepository:IGenericRepository<Trainer>
    {

        Task<Trainer?> GetTrainersWithCurrentOrUpcomingTrainerAsync(int TrainerId , DateTime now , CancellationToken ct = default);

    }
}
