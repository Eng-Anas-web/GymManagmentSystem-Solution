using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.ModelView;
using GymManagmentSystem.Repositories.InterFaces;
using GymManagmentSystem.Services.Interfaces;

namespace GymManagmentSystem.Services.Classces
{
    public class MemberShipService:IMemberShipService
    {
        private readonly IMemberShips _memberShip;
        private readonly IMapper _mapper;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipsRepository _memberShipsRepository;

        public MemberShipService(IMemberShips memberShip , IMapper mapper , IPlanRepository planRepository , IMemberShipsRepository memberShipsRepository)
        {
            _memberShip = memberShip;
            _mapper = mapper;
            _planRepository = planRepository;
            _memberShipsRepository = memberShipsRepository;
        }

        public async Task<bool> CancelMemberShipAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var memberShip = await _memberShip.FirsOrDefaultAsync(m => m.MembersId == memberId && m.EndDate > now , tracing:true , ct:ct);
            if (memberShip == null)
                return false;
            int effected;
            if(memberShip.StartDate > now)
            {
                effected = await _memberShip.DeleteAsync(memberShip, ct);
            }
            else
            {
                memberShip.EndDate = now;
                memberShip.UpdatedAt = now;

                effected = await _memberShip.UpdateAsync(ct);
            }

            return effected > 0;
        }

        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            if (!await _memberShipsRepository.AnyAsync(m => m.Id == model.MemberId, ct))
                return false;

            var plan = await _planRepository.GetPlainById(model.PlanId, ct);

            if (plan is null || !plan.IsActive)
                return false; 

            var now = DateTime.UtcNow;

            var startDate = model.StartDate ?? now;

            if (startDate < now.Date)
                return false;

            var latestEndDate = await _memberShipsRepository.GetLatestEndDateAsync(model.MemberId, now, ct);

            if (latestEndDate.HasValue && startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;
            var entity = new MemberShip
            {
                MembersId = model.MemberId,
                PlainId = model.PlanId,
                createdAt = now,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
            return await _memberShip.AddSync(entity, ct) > 0;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default)
        {
            var memberShips = await _memberShip.GetAllMemberShipWithMemberAndPlan(ct: ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberShips);

        }


        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemerForDropDownAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now; 
            var member = await _memberShipsRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(member);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plan = await _planRepository.GetAllAsync(p => p.IsActive , ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plan);
        }
    }
}
