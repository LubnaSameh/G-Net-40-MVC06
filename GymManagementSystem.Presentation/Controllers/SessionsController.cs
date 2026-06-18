using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using GymManagementSystem.BLL.DTOs;
using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.Presentation.ViewModels;

namespace GymManagementSystem.Presentation.Controllers;

[Authorize]
public class SessionsController : Controller
{
    private readonly ISessionService _sessionService;
    private readonly ITrainerService _trainerService;
    private readonly ICategoryService _categoryService;

    public SessionsController(
        ISessionService sessionService,
        ITrainerService trainerService,
        ICategoryService categoryService)
    {
        _sessionService = sessionService;
        _trainerService = trainerService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var sessions = await _sessionService.GetAllSessionsAsync();
        return View(sessions);
    }

    public async Task<IActionResult> Schedule()
    {
        var sessions = await _sessionService.GetAllSessionsAsync();
        return View(sessions);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSessionViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return View(model);
        }

        if (!DateTime.TryParse(model.StartTimeOnly, out var startTime))
            startTime = TimeSpan.TryParse(model.StartTimeOnly, out var ts) ? DateTime.Today.Add(ts) : DateTime.Today.AddHours(9);

        if (!DateTime.TryParse(model.EndTimeOnly, out var endTime))
            endTime = TimeSpan.TryParse(model.EndTimeOnly, out var ts2) ? DateTime.Today.Add(ts2) : DateTime.Today.AddHours(10);

        var dto = new CreateSessionDto
        {
            Description = model.Description,
            Capacity = model.Capacity,
            StartDate = model.StartDateOnly.Date + startTime.TimeOfDay,
            EndDate = model.EndDateOnly.Date + endTime.TimeOfDay,
            TrainerId = model.TrainerId,
            CategoryId = model.CategoryId
        };

        await _sessionService.CreateSessionAsync(dto);
        TempData["SuccessMessage"] = "Session Created Successfully";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var session = await _sessionService.GetSessionByIdAsync(id);
        if (session == null) return NotFound();
        return View(session);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var session = await _sessionService.GetSessionByIdAsync(id);
        if (session == null) return NotFound();

        var viewModel = new UpdateSessionViewModel
        {
            Description = session.Description,
            StartDateOnly = session.StartDate.Date,
            StartTimeOnly = session.StartDate.ToString("HH:mm"),
            EndDateOnly = session.EndDate.Date,
            EndTimeOnly = session.EndDate.ToString("HH:mm"),
            TrainerId = session.TrainerId
        };

        await PopulateDropdownsAsync();
        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return View(model);
        }

        if (!DateTime.TryParse(model.StartTimeOnly, out var startTime))
            startTime = TimeSpan.TryParse(model.StartTimeOnly, out var ts) ? DateTime.Today.Add(ts) : DateTime.Today.AddHours(9);

        if (!DateTime.TryParse(model.EndTimeOnly, out var endTime))
            endTime = TimeSpan.TryParse(model.EndTimeOnly, out var ts2) ? DateTime.Today.Add(ts2) : DateTime.Today.AddHours(10);

        var dto = new UpdateSessionDto
        {
            Id = id,
            Description = model.Description,
            StartDate = model.StartDateOnly.Date + startTime.TimeOfDay,
            EndDate = model.EndDateOnly.Date + endTime.TimeOfDay,
            TrainerId = model.TrainerId
        };

        await _sessionService.UpdateSessionAsync(dto);
        TempData["SuccessMessage"] = "Session Updated Successfully";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _sessionService.DeleteSessionAsync(id);
        TempData["SuccessMessage"] = "Session Deleted Successfully";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync()
    {
        var trainers = await _trainerService.GetAllTrainersAsync();
        ViewBag.Trainers = new SelectList(trainers, "Id", "Name");

        var categories = await _categoryService.GetAllCategoriesAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "CategoryName");

        var times = new List<SelectListItem>();
        for (int h = 0; h < 24; h++)
        {
            var val = $"{h:D2}:00";
            times.Add(new SelectListItem { Value = val, Text = val });
            val = $"{h:D2}:30";
            times.Add(new SelectListItem { Value = val, Text = val });
        }
        ViewBag.Times = new SelectList(times, "Value", "Text");
    }
}
