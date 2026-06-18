using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.Presentation.Models;

namespace GymManagementSystem.Presentation.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IAnalyticsService _analyticsService;

    public HomeController(ILogger<HomeController> logger, IAnalyticsService analyticsService)
    {
        _logger = logger;
        _analyticsService = analyticsService;
    }

    public async Task<IActionResult> Index()
    {
        var analytics = await _analyticsService.GetAnalyticsAsync();
        return View(analytics);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
