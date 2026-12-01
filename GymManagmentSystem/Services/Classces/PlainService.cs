using GymManagmentSystem.ModelView;
using GymManagmentSystem.Repositories.InterFaces;
using GymManagmentSystem.Services.Interfaces;

namespace GymManagmentSystem.Services.Classces
{
    public class PlainService : IPlainService
    {

        private readonly IPlanRepository _planRepository;
        private readonly IMemberShips _memberShips;

        public PlainService(IPlanRepository planRepository , IMemberShips memberShips)
        {
            _planRepository = planRepository;
            _memberShips = memberShips;

        }

        public async Task<IEnumerable<PlainModel>> GetAllPlainAsync(CancellationToken ct = default)
        {
            var Plans = await _planRepository.GetAllAsync();
            return Plans.Select(p => new PlainModel
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Name = p.Name,
                Price = p.Price,

            }).OrderBy(p => p.DurationDays);
        }

        public async Task<UpdateModel?> GetPlainViewModelAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlainById(id , ct);
            if (plan is null || !plan.IsActive) return null;
            if(await _memberShips.AnyAsync(m => m.PlainId == id && m.EndDate > DateTime.Now))
                return null;
            return new UpdateModel()
            {
                PlainName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
        }


        public async Task<bool> UpdatePlainAsync(int id, UpdateModel updateModel, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlainById(id, ct);
            if (plan is null || !plan.IsActive) return false;
            if (await _memberShips.AnyAsync(m => m.PlainId == id && m.EndDate > DateTime.Now))
                return false;
            plan.Price = updateModel.Price;
            plan.DurationDays = updateModel.DurationDays;
            plan.Description = updateModel.Description;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;

        }

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlainById(planId ,ct);
            if (plan is null ||(await _memberShips.AnyAsync(m => m.PlainId == planId && m.EndDate > DateTime.Now)))
                return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }
    }
}
