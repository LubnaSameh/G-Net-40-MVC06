using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.Presentation.ViewModels;

namespace GymManagementSystem.Presentation.Controllers;

[Authorize]
public class MembershipsController : Controller
{
    private readonly IMembershipService _membershipService;
    private readonly IMemberService _memberService;
    private readonly IPlanService _planService;

    public MembershipsController(IMembershipService membershipService, IMemberService memberService, IPlanService planService)
    {
        _membershipService = membershipService;
        _memberService = memberService;
        _planService = planService;
    }

    public async Task<IActionResult> Index()
    {
        var memberships = await _membershipService.GetAllMembershipsAsync();
        return View(memberships);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var members = await _memberService.GetAllMembersAsync();
        var plans = await _planService.GetAllPlansAsync();

        var model = new CreateMembershipViewModel
        {
            Members = members.Select(m => new MemberSelectViewModel { Id = m.Id, Name = m.Name }).ToList(),
            Plans = plans.Select(p => new PlanSelectViewModel { Id = p.Id, Name = p.Name }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMembershipViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var members = await _memberService.GetAllMembersAsync();
            var plans = await _planService.GetAllPlansAsync();
            model.Members = members.Select(m => new MemberSelectViewModel { Id = m.Id, Name = m.Name }).ToList();
            model.Plans = plans.Select(p => new PlanSelectViewModel { Id = p.Id, Name = p.Name }).ToList();
            return View(model);
        }

        await _membershipService.CreateMembershipAsync(model.MemberId, model.PlanId, model.StartDate, model.EndDate);
        TempData["SuccessMessage"] = "Membership created successfully";
        return RedirectToAction(nameof(Index));
    }
}
