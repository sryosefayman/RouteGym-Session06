using Microsoft.AspNetCore.Mvc;
using RouteGym.Services;
using RouteGym.ViewModels;

namespace RouteGym.Controllers;

public class PlanController : Controller
{
    private readonly IPlanService _planService;

    public PlanController(IPlanService planService)
    {
        _planService = planService;
    }

    public IActionResult Index() => View(_planService.GetAll());

    public IActionResult Edit(int id)
    {
        var plan = _planService.GetForEdit(id);
        if (plan is null)
        {
            TempData["ErrorMessage"] = "Plan not found.";
            return RedirectToAction(nameof(Index));
        }
        return View(plan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, UpdatePlanViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = _planService.Update(id, model);
        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Plan updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleStatus(int id)
    {
        var result = _planService.ToggleStatus(id);
        if (result.Succeeded)
            TempData["SuccessMessage"] = "Plan status changed.";
        else
            TempData["ErrorMessage"] = result.Error;

        return RedirectToAction(nameof(Index));
    }
}
