using AutoMapper.Execution;
using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.InterFaces
{
    public interface IMemberShipsRepository:IGenericRepository<Members>
    {
        Task<Members?> GetMembersWithCurrentOrUpcomingMemberShipsAsync(int memberId, DateTime now , CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId , DateTime now , CancellationToken ct = default);

    }
}
