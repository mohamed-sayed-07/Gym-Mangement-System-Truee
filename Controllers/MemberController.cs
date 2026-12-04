using Gym_Mangement_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Mangement_System.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _MemberService;
        public MemberController(IMemberService memberService)
        {
            _MemberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _MemberService.GetAllMembersAsync(ct);
            return View(members);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var memberDetails = await _MemberService.GetMemberDetailsByIdAsync(id, ct);
            if (memberDetails == null)
            {
               TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(memberDetails);
        }
    }
}
