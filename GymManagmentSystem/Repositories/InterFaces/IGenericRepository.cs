using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.InterFaces
{
    public interface IGenericRepository<TEnitity> where TEnitity:BaseEntity
    {
        Task<IEnumerable<TEnitity>> GetAllAsync(CancellationToken ct = default);
        Task<TEnitity?> FirsOrDefaultAsync(Expression<Func<TEnitity, bool>> predicate, bool tracing = false, CancellationToken ct = default);
        Task<int> AddSync(TEnitity entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEnitity, bool>> predicat, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(TEnitity entity, CancellationToken ct = default);
        Task<int> CountAsync(Expression<Func<TEnitity, bool>>? predicate = null, CancellationToken ct = default);
    }
}
