using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.ModelView;
using GymManagmentSystem.Repositories.InterFaces;
using GymManagmentSystem.Services.Interfaces;

namespace GymManagmentSystem.Services.Classces
{
    public class TrainerService:ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;
        private readonly ISessionRepo _sessionRepo;

        public TrainerService(ITrainerRepository trainerRepository , IMapper mapper , ISessionRepo sessionRepo)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
            _sessionRepo = sessionRepo;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var IsOldLong = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-20);
            if (!IsOldLong) return false;
            if(await _trainerRepository.AnyAsync(t => t.Email == model.Email)) return false;
            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone)) return false;

            var trainer = _mapper.Map<Trainer>(model);
            var result = await _trainerRepository.AddSync(trainer, ct) > 0;
            return result;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTRainerAsync(CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetAllAsync(ct);
            var trainerViewModel = _mapper.Map<IEnumerable<TrainerViewModel>>(trainer);
            return trainerViewModel;
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
 
            var trainer = await _trainerRepository.FirsOrDefaultAsync(m => m.Id == trainerId, ct: ct);
            return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int TrainerId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var trainerDetails = await _trainerRepository.GetTrainersWithCurrentOrUpcomingTrainerAsync(TrainerId  , now, ct);
            if (trainerDetails is null) return null;
            var trainerDetailsModel = _mapper.Map<TrainerDetailsViewModel>(trainerDetails);
            return trainerDetailsModel;
        }

        public async Task<bool> GetUpdateTrainerDetailsAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirsOrDefaultAsync(t => t.Id == id , tracing:true , ct:ct);
            if (trainer is null) return false;
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != id, ct)) return false ;
            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != id, ct)) return false;
            _mapper.Map(model, trainer);
            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var traienr = await _trainerRepository.FirsOrDefaultAsync(t  => t.Id == id , tracing: true , ct:ct);
            if(traienr is null) return false;
            if (await _sessionRepo.AnyAsync(t => t.TrainerId == id, ct)) return false;
            return await _trainerRepository.DeleteAsync(traienr, ct) > 0;

        }
    }
}
