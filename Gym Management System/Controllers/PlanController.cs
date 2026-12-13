using Gym_Management_System.Context;
using Gym_Management_System.Entities;
using Gym_Management_System.Repositories.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Plans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Gym_Management_System.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private IPlanService _planService;
        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index()
        {
            var plans=await _planService.GetAllPlansAsync();
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int Id,CancellationToken ct)
        {
            var plan = await _planService.GetPlanViewModelAsync(Id, ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "This Plan can't be Edited";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id,UpdatePlanViewModel UpdatedPlan,CancellationToken ct)
        {
            if(!ModelState.IsValid) return View(UpdatedPlan);


            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Plan Failed to Updated";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "This Plan Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id,CancellationToken ct)
        {
            var toggle = await _planService.ToggleActivationAsync(id, ct);
            if(toggle)
            {
                TempData["SuccessMessage"] = "Plan Status changed";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to change plan status";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
