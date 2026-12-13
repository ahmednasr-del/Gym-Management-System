using Gym_Management_System.Entities;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Memberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Gym_Management_System.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? memberId,CancellationToken ct)
        {
            await PopulatDropDownAsync(ct);
            return View(new CreateMembershipvViewModel()
            {
                MemberId = memberId ?? 0,
                StartDate = DateTime.Today,
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipvViewModel model, CancellationToken ct)
        {
            await PopulatDropDownAsync(ct);
            if (!ModelState.IsValid)
            {
                await PopulatDropDownAsync(ct);
                return View(model);
            }

            var result = await _membershipService.CreateMembershipAsync(model, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Membership Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Can not Create this membership");
                await PopulatDropDownAsync(ct);
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId,CancellationToken ct)
        {
            var result =await _membershipService.CancelMembershipAsync(memberId, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Membership Cancelled";
                
            }
            else
            {
                TempData["ErrorMessage"] = "Membership can't be Cancelled";
            }

                return RedirectToAction(nameof(Index));
        }
        private async Task PopulatDropDownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
        }
    }
}
