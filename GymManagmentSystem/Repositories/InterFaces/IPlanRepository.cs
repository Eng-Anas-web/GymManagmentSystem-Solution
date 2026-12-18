using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.InterFaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plain>> GetAllAsync(Expression<Func<Plain , bool>>? predicate = null , CancellationToken ct = default);
        Task<Plain?> GetPlainById(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
    }
}
