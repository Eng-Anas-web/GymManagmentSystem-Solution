using GymManagmentSystem.ModelView;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface IAnlayticsService
    {
        Task<AnlayticsViewModel> GetAnlayticsDataAsync(CancellationToken ct = default);
    }
}
