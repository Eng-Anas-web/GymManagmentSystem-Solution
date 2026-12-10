using AutoMapper.Execution;
using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.InterFaces
{
    public interface IMemberShipsRepository:IGenericRepository<Members>
    {
        Task<Members?> GetMembersWithCurrentOrUpcomingMemberShipsAsync(int memberId, DateTime now , CancellationToken ct = default);
    }
}
