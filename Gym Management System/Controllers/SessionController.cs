using Gym_Management_System.Repositories.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Classes;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_Management_System.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        private readonly ITrainerRepository _trainerRepository;

        public SessionController(ISessionService sessionService, ITrainerRepository trainerRepository)
        {
            _sessionService = sessionService;
            _trainerRepository = trainerRepository;
        }

        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            var trainers= await _trainerRepository.GetAllAsync(ct);
            var model = new CreateSessionViewModel
            {
                Trainers = trainers.Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name
                })
            };
            return View(model);
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model,CancellationToken ct = default)
        {
           if(!ModelState.IsValid) return View(model);

            var result = await _sessionService.CreateSessionAsync(model, ct);

           if (!result)
           {
               ModelState.AddModelError("", "Unable to schedule session. Trainer may be busy.");
               model.Trainers = await GetTrainersAsync(ct);
                return View(model);
           }

               TempData["Success"] = "Session scheduled successfully.";

               return RedirectToAction(nameof(Index));
        }

        private async Task<IEnumerable<SelectListItem>> GetTrainersAsync(CancellationToken ct)
        {
            var trainers = await _trainerRepository.GetAllAsync();

            return trainers.Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = t.Name
            });
        }
    }
}
