using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Trainers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Gym_Management_System.Controllers
{
    [Authorize]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainer);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id,CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);

            if (trainer is null)
                return NotFound();

            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model,CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(model);

            var trainer = await _trainerService.CreateTrainerAsync(model, ct);

            if (!trainer)
            {
                ModelState.AddModelError(string.Empty, "Trainer email or phone already exists");
                return View(model);
            }
            TempData["SuccessMessage"] = "Trainer Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerByIdAsync(id, ct);
            if (trainer is null) return NotFound();

            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id,CancellationToken ct = default)
        {
            var deleted = await _trainerService.RemoveTrainerAsync(id, ct);
            if (!deleted)
            {
                TempData["ErrorMessage"] = "Failed to delete trainer.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Trainer deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerForEditAsync(id, ct);

            if (trainer is null) return NotFound();

            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(model);

            var isUpdated= await _trainerService.UpdateTrainerAsync(model, ct);

            if (!isUpdated)
            {
                ModelState.AddModelError(string.Empty, "Email or phone already belongs to another trainer.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction(nameof(Index));
        }


    }
}
