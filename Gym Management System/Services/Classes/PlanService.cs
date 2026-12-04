using AspNetCoreGeneratedDocument;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Plans;
using Microsoft.AspNetCore.Routing.Matching;

namespace Gym_Management_System.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync();

            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Price = p.Price
            }).OrderBy(p => p.DurationDays);

            return planViewModels;
        }

        public async Task<UpdatePlanViewModel> GetPlanViewModelAsync(int planId, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);

            if(plan is null || !plan.IsActive)
            {
                return null!;
            }
            if(await _membershipRepository.AnyAsync(m=>m.Id== planId&&m.EndDate > DateTime.Now,ct))
            {
                return null!;
            }
            return new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null)
            {
                return false;
            }
            if (await _membershipRepository.AnyAsync(m => m.Id == id && m.EndDate > DateTime.Now, ct))
            {
                return false;
            }
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct)
        {
            var plan = await  _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return false;
            }
            if (await _membershipRepository.AnyAsync(m => m.Id == id && m.EndDate > DateTime.Now, ct))
            {
                return false;
            }

            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.Description = model.Description;

            return await _planRepository.UpdateAsync(ct) > 0;
        }
    }
}
