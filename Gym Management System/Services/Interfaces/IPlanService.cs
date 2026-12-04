using Gym_Management_System.ViewModels.Plans;

namespace Gym_Management_System.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdatePlanViewModel> GetPlanViewModelAsync(int planId, CancellationToken ct);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model,CancellationToken ct);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
