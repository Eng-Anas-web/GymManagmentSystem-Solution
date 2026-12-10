using AutoMapper;
using GymManagmentSystem.ModelView;
using GymManagmentSystem.Repositories.InterFaces;
using GymManagmentSystem.Services.Interfaces;

namespace GymManagmentSystem.Services.Classces
{
    public class SessionService:ISessionService
    {
        private readonly ISessionRepo _sessionRepo;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepo sessionRepo , IMapper mapper)
        {
            _sessionRepo = sessionRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct = default)
        {
            var memberShip = await _sessionRepo.GetAllSessionWithTrainer(ct:ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(memberShip);

        }
    }
}
