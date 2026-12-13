using AutoMapper;
using Gym_Management_System.Entities;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Sessions;

namespace Gym_Management_System.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;
        private readonly ITrainerRepository _trainerRepository;
        public SessionService(ISessionRepository sessionRepository, IMapper mapper, ITrainerRepository trainerRepository)
        {
            _sessionRepository = sessionRepository;
            _mapper = mapper;
            _trainerRepository = trainerRepository;
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.AnyAsync(m => m.Id == model.TrainerId,ct);

            if (!trainer) return false;

            if (model.EndTime <= model.StartTime) return false;

            if (model.EndTime <= DateTime.Now) return false;

            var sessions = await _sessionRepository.GetAllAsync(ct);

            bool isBusy = sessions.Any(s =>
      s.TrainerId == model.TrainerId &&
      s.StartDate < model.EndTime &&
      s.EndDate > model.StartTime
  ); 
            if(isBusy) return false;

            var session = _mapper.Map<Session>(model);

            return await _sessionRepository.AddAsync(session, ct) > 0;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
           var sessions = await _sessionRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }
    }
}
