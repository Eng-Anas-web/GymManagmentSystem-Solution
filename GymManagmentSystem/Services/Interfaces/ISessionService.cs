using GymManagmentSystem.ModelView;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct = default);
    }
}
