using Gym_Management_System.ViewModels;

namespace Gym_Management_System.Services.Interfaces
{
    public interface IAnalyticsService
    {
        public Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default);
    }
}
