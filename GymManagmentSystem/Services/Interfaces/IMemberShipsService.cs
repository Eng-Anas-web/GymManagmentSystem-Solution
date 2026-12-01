using GymManagmentSystem.ModelView;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface IMemberShipsService
    {
        Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<MemberDatilsViewModel?> GetMemberDatilsAsync(int meberId, CancellationToken ct = default); 
    }
}
