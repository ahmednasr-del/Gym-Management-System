using Gym_Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management_System.Controllers
{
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
    }
}
