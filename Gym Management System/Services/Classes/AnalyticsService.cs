using Gym_Management_System.Entities;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels;

namespace Gym_Management_System.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IGenericRepository<Session> _sessionRepository;
        private readonly IPlanRepository _planRepository;

        public AnalyticsService(IGenericRepository<Member> memberRepository,IGenericRepository<Trainer> trainerRepository ,IGenericRepository<Session> sessionRepository,IPlanRepository planRepository)
        {
            _memberRepository = memberRepository;
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _planRepository = planRepository;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
           var now = DateTime.Now;

            var activePlan = await _planRepository.GetAllAsync(p => p.IsActive, ct);

            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepository.CountAsync(ct: ct),
                ActiveMembers = await _memberRepository.CountAsync(m => m.Memberships.Any(s => s.StartDate <= now && s.EndDate > now),ct),
                TotalTrainers = await _trainerRepository.CountAsync(ct:ct),
                ActivePlans = activePlan.Count(),
                UpcomingSessions = await _sessionRepository.CountAsync(m=>m.StartDate >now,ct ),
                OngoingSessions = await _sessionRepository.CountAsync(m => m.StartDate <= now && m.EndDate > now, ct),
                CompletedSessions = await _sessionRepository.CountAsync(m => m.EndDate <= now, ct)
            };
        }
    }
}
