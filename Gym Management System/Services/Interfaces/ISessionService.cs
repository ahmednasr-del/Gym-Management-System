using Gym_Management_System.ViewModels.Sessions;

namespace Gym_Management_System.Services.Interfaces
{
    public interface ISessionService
    {
        public Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);

        public Task<bool> CreateSessionAsync(CreateSessionViewModel model,CancellationToken ct = default);
    }
}
