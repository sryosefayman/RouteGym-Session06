using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RouteGym.Services;
using RouteGym.ViewModels;

namespace RouteGym.Controllers;

public class SessionController : Controller
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public IActionResult Index() => View(_sessionService.GetAll());

    public IActionResult Details(int id)
    {
        var session = _sessionService.GetDetails(id);
        if (session is null) return NotFoundRedirect();
        return View(session);
    }

    public IActionResult Create()
    {
        LoadTrainers();
        return View(new CreateSessionViewModel { Capacity = 10 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateSessionViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = _sessionService.Create(model);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Session scheduled.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
        }

        LoadTrainers();
        return View(model);
    }

    public IActionResult Edit(int id)
    {
        var session = _sessionService.GetForEdit(id);
        if (session is null)
        {
            TempData["ErrorMessage"] = "Session not found, or it already started and can't be edited.";
            return RedirectToAction(nameof(Index));
        }
        LoadTrainers();
        return View(session);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, UpdateSessionViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = _sessionService.Update(id, model);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Session updated.";
                return RedirectToAction(nameof(Index));
            }
            if (result.Field is null)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(result.Field, result.Error!);
        }

        LoadTrainers();
        return View(model);
    }

    public IActionResult Delete(int id)
    {
        var session = _sessionService.GetDetails(id);
        if (session is null) return NotFoundRedirect();
        return View(session);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var result = _sessionService.Delete(id);
        if (result.Succeeded)
            TempData["SuccessMessage"] = "Session deleted.";
        else
            TempData["ErrorMessage"] = result.Error;

        return RedirectToAction(nameof(Index));
    }

    private void LoadTrainers() =>
        ViewBag.Trainers = new SelectList(_sessionService.GetTrainerOptions(), "Value", "Text");

    private IActionResult NotFoundRedirect()
    {
        TempData["ErrorMessage"] = "Session not found.";
        return RedirectToAction(nameof(Index));
    }
}
