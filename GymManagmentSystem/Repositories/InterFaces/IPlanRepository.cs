using GymManagmentSystem.Entities;

namespace GymManagmentSystem.Repositories.InterFaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plain>> GetAllAsync(CancellationToken ct = default);
        Task<Plain?> GetPlainById(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
    }
}
