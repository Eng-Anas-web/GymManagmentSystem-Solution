using GymManagmentSystem.Entities;
using GymManagmentSystem.ModelView;
using GymManagmentSystem.Repositories.InterFaces;
using GymManagmentSystem.Services.Interfaces;

namespace GymManagmentSystem.Services.Classces
{
    public class AnlayticsService : IAnlayticsService
    {
        private readonly IGenericRepository<Members> _memberRepo;
        private readonly IGenericRepository<Trainer> _trainerRepo;
        private readonly IGenericRepository<Session> _sessionRepo;
        private readonly IPlanRepository _planRepository;

        public AnlayticsService(IGenericRepository<Members> memberRepo  , IGenericRepository<Trainer> trainerRepo , IGenericRepository<Session> sessionRepo , IPlanRepository planRepository)
        {
            _memberRepo = memberRepo;
            _trainerRepo = trainerRepo;
            _sessionRepo = sessionRepo;
            _planRepository = planRepository;
        }
        public async Task<AnlayticsViewModel> GetAnlayticsDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var activePlans = await _planRepository.GetAllAsync(p => p.IsActive, ct);
            return new AnlayticsViewModel
            {
                TotalMembers = await _memberRepo.CountAsync(ct: ct),
                ActiveMembers = await _memberRepo.CountAsync(m => m.MemberSubscriptions.Any(s => s.StartDate <= now && s.EndDate > now), ct),
                TotalTrainers = await _trainerRepo.CountAsync(ct: ct),
                ActivePlans =  activePlans.Count(),
                UpcomingSessions = await _sessionRepo.CountAsync(s => s.StartDate > now, ct),
                OngionSessions = await _sessionRepo.CountAsync(s => s.StartDate <= now && s.EndDate > now, ct),
                CompletedSessions = await _sessionRepo.CountAsync(s => s.EndDate <= now, ct)

            };
        }
    }
}
