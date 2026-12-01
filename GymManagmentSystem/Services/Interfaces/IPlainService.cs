using GymManagmentSystem.ModelView;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface IPlainService
    {
        Task<IEnumerable<PlainModel>> GetAllPlainAsync(CancellationToken ct = default);
        Task<UpdateModel?> GetPlainViewModelAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlainAsync(int id, UpdateModel updateModel, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int planId , CancellationToken ct = default);

    }
}
