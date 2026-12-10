using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.InterFaces
{
    public interface IMemberShips:IGenericRepository<MemberShip>
    {
        Task<List<MemberShip>> GetAllMemberShipWithMemberAndPlan(Expression<Func<MemberShip, bool>> predicate = null, CancellationToken ct = default);
    }
}
