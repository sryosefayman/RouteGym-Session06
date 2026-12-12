using Microsoft.AspNetCore.Mvc;
using RouteGym.Services;
using RouteGym.ViewModels;

namespace RouteGym.Controllers;

public class TrainerController : Controller
{
    private readonly ITrainerService _trainerService;

    public TrainerController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    public IActionResult Index() => View(_trainerService.GetAll());

    public IActionResult Details(int id)
    {
        var trainer = _trainerService.GetDetails(id);
        if (trainer is null) return NotFoundRedirect();
        return View(trainer);
    }

    public IActionResult Create() => View(new CreateTrainerViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateTrainerViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = _trainerService.Create(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
            return View(model);
        }

        TempData["SuccessMessage"] = $"Trainer \"{model.Name}\" added.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var trainer = _trainerService.GetForEdit(id);
        if (trainer is null) return NotFoundRedirect();
        return View(trainer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, TrainerToUpdateViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = _trainerService.Update(id, model);
        if (!result.Succeeded)
        {
            if (result.Field is null)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(result.Field, result.Error!);
            return View(model);
        }

        TempData["SuccessMessage"] = "Trainer updated.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var trainer = _trainerService.GetDetails(id);
        if (trainer is null) return NotFoundRedirect();
        return View(trainer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var result = _trainerService.Delete(id);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Trainer deleted.";
            return RedirectToAction(nameof(Index));
        }

        TempData["ErrorMessage"] = result.Error;
        return RedirectToAction(nameof(Details), new { id });
    }

    private IActionResult NotFoundRedirect()
    {
        TempData["ErrorMessage"] = "Trainer not found.";
        return RedirectToAction(nameof(Index));
    }
}
