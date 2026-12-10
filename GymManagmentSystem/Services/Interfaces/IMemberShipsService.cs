using GymManagmentSystem.ModelView;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface IMemberShipsService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct  = default);
        Task<MemberDatilsViewModel> GetMemberDetailsAsync(int memberId, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel model , CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int MemberId, CancellationToken ct = default);
        Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct = default);
    }
}
