using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.InterFaces
{
    public interface ISessionRepo:IGenericRepository<Session>
    {
        Task<List<Session>> GetAllSessionWithTrainer(Expression<Func<Session, bool>> predicate = null, CancellationToken ct = default);
    }
}
