using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.BLL.DTOs;
using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.Presentation.ViewModels;

namespace GymManagementSystem.Presentation.Controllers;

[Authorize]
public class TrainersController : Controller
{
    private readonly ITrainerService _trainerService;

    public TrainersController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    public async Task<IActionResult> Index()
    {
        var trainers = await _trainerService.GetAllTrainersAsync();
        return View(trainers);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(TrainerViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var dto = new TrainerDto
        {
            Name = model.Name,
            Email = model.Email,
            Phone = model.Phone,
            Specialization = model.Specialization,
            Photo = model.Photo
        };

        await _trainerService.CreateTrainerAsync(dto);
        TempData["SuccessMessage"] = "Trainer Created Successfully";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var trainer = await _trainerService.GetTrainerByIdAsync(id);
        if (trainer == null) return NotFound();

        var viewModel = new TrainerViewModel
        {
            Id = trainer.Id,
            Name = trainer.Name,
            Email = trainer.Email,
            Phone = trainer.Phone,
            Specialization = trainer.Specialization,
            Photo = trainer.Photo
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(TrainerViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var dto = new TrainerDto
        {
            Id = model.Id,
            Name = model.Name,
            Email = model.Email,
            Phone = model.Phone,
            Specialization = model.Specialization,
            Photo = model.Photo
        };

        await _trainerService.UpdateTrainerAsync(dto);
        TempData["SuccessMessage"] = "Trainer Updated Successfully";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _trainerService.DeleteTrainerAsync(id);
        TempData["SuccessMessage"] = "Trainer Deleted Successfully";
        return RedirectToAction(nameof(Index));
    }
}
