using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.ModelView;
using GymManagmentSystem.Repositories.InterFaces;
using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.VisualBasic;

namespace GymManagmentSystem.Services.Classces
{
    public class MemberShipsService:IMemberShipsService
    {
        private readonly IMemberShipsRepository _memberShipsRepository;
        private readonly IMapper _mapper;
        private readonly IMemberShips _memberShips;

        public MemberShipsService(IMemberShipsRepository memberShipsRepository , IMapper mapper , IMemberShips memberShips)
        {
            _memberShipsRepository = memberShipsRepository;
           _mapper = mapper;
            _memberShips = memberShips;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var IsOldLong = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!IsOldLong) return false;
            if(await _memberShipsRepository.AnyAsync(m => m.Email == model.Email)) return false;
            if (await _memberShipsRepository.AnyAsync(m => m.Phone == model.Phone)) return false;

            var member = _mapper.Map<Members>(model);
            var result = await _memberShipsRepository.AddSync(member , ct) > 0;
            return result;
        }

        public async Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberShipsRepository.FirsOrDefaultAsync(m => m.Id == memberId , tracing:true , ct:ct);
            if(member is null) return false;
            var now = DateTime.Now;
            if(await _memberShips.AnyAsync(m => m.MembersId == memberId && m.EndDate > now , ct)) return false;
            return await _memberShipsRepository.DeleteAsync(member, ct) > 0;

        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
           var members = await _memberShipsRepository.GetAllAsync(ct);
            var viewModel = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return viewModel;
        }

        public async Task<MemberDatilsViewModel> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberShipsRepository.GetMembersWithCurrentOrUpcomingMemberShipsAsync(memberId , now  , ct);
            if (member is null) return null;
            var viewModel = _mapper.Map<MemberDatilsViewModel>(member);
            var subcShip = member.MemberSubscriptions.FirstOrDefault();
            if(subcShip is not null)
            {
                viewModel.MemberShipStatus = subcShip.Status;
            }
            return viewModel;

        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int MemberId, CancellationToken ct = default)
        {
            var member = await _memberShipsRepository.FirsOrDefaultAsync(m => m.Id == MemberId, ct:ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberShipsRepository.FirsOrDefaultAsync(m => m.Id == id, tracing: true, ct: ct);

                if (member is null) return false;
                if(await _memberShipsRepository.AnyAsync(m => m.Email == model.Email && m.Id != id)) return false;
            if (await _memberShipsRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id)) return false;
            _mapper.Map(model, member);
            return await _memberShipsRepository.UpdateAsync(ct) > 0;
        }
    }
}
