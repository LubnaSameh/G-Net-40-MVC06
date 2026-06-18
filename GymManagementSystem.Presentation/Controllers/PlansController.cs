using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.BLL.Interfaces;

namespace GymManagementSystem.Presentation.Controllers;

[Authorize]
public class PlansController : Controller
{
    private readonly IPlanService _planService;

    public PlansController(IPlanService planService)
    {
        _planService = planService;
    }

    public async Task<IActionResult> Index()
    {
        var plans = await _planService.GetAllPlansAsync();
        return View(plans);
    }

    public async Task<IActionResult> Details(int id)
    {
        var plan = await _planService.GetPlanByIdAsync(id);
        if (plan == null) return NotFound();
        return View(plan);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        await _planService.TogglePlanStatusAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
