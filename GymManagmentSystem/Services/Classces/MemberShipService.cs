using AutoMapper;
using GymManagmentSystem.ModelView;
using GymManagmentSystem.Repositories.InterFaces;
using GymManagmentSystem.Services.Interfaces;

namespace GymManagmentSystem.Services.Classces
{
    public class MemberShipService:IMemberShipService
    {
        private readonly IMemberShips _memberShip;
        private readonly IMapper _mapper;

        public MemberShipService(IMemberShips memberShip , IMapper mapper)
        {
            _memberShip = memberShip;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default)
        {
            var memberShips = await _memberShip.GetAllMemberShipWithMemberAndPlan(ct: ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberShips);

        }
    }
}
