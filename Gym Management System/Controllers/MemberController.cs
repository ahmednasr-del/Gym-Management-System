using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management_System.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }
        public async Task<IActionResult> Details(int id,CancellationToken ct)
        {
            var members = await _memberService.GetMemberDetailsAsync(id, ct);
            if(members is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(members);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct = default)
        {
            if (model.PhotoFile == null || model.PhotoFile.Length == 0)
            {
                ModelState.AddModelError(nameof(model.PhotoFile), "Please select a profile photo.");
            }

            if (!ModelState.IsValid)
                return View(model);

            var member = await _memberService.CreateMemberAsync(model, ct);

            if (!member)
            {
                ModelState.AddModelError(string.Empty, "Member email or phone exists or is not old enough");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,UpdateMemberViewModel model,CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _memberService.UpdateMemberDetailsAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "No changes were saved");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Delete(int id,CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id,CancellationToken ct = default)
        {
           var result = await _memberService.RemoveMemberAsync(id, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Member removed Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Member can't be deleted";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
