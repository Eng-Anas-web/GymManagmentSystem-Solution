using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.InterFaces
{
    public interface IMemberShipsRepository
    {
        Task<IEnumerable<Members>> GetAllAsync(CancellationToken ct);
        Task<Members?> FirstOrDefault(Expression<Func<Members, bool>> predicat, bool tracking = false, CancellationToken ct = default);
        Task<Members?> GetMemberWithCurrentOrUpcomingMemberShipsAsync(int memberId , DateTime now , CancellationToken ct =default);

    }
}
