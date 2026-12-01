using AutoMapper;
using GymManagmentSystem.ModelView;
using GymManagmentSystem.Repositories.InterFaces;
using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace GymManagmentSystem.Services.Classces
{
    public class MemberShipsService: IMemberShipsService
    {
        private readonly IMemberShipsRepository _memberShipsRepository;
        private readonly IMapper _mapper;

        public MemberShipsService(IMemberShipsRepository memberShipsRepository ,IMapper mapper )
        {
            _memberShipsRepository = memberShipsRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var member = await _memberShipsRepository.GetAllAsync(ct);
            var viewModels = _mapper.Map<IEnumerable<MemberViewModel>>(member);
            return viewModels;
        }

        public async Task<MemberDatilsViewModel?> GetMemberDatilsAsync(int meberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberShipsRepository.GetMemberWithCurrentOrUpcomingMemberShipsAsync(meberId, now, ct);
            if (member is null) return null;
            var viewModel = _mapper.Map<MemberDatilsViewModel>(member);
            var membership = member.GetMemberShips.FirstOrDefault();

            if (membership is not null)
                 viewModel.MemberShipStatus = membership.Status;
            return viewModel;
        }
    }
}
