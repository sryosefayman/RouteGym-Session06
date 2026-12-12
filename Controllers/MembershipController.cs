using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RouteGym.Services;
using RouteGym.ViewModels;

namespace RouteGym.Controllers;

public class MembershipController : Controller
{
    private readonly IMembershipService _membershipService;

    public MembershipController(IMembershipService membershipService)
    {
        _membershipService = membershipService;
    }

    public IActionResult Index()
    {
        return View(_membershipService.GetCurrent());
    }

    public IActionResult Create(int? memberId)
    {
        LoadDropdowns();
        return View(new CreateMemberShipViewModel { MemberId = memberId ?? 0, StartDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateMemberShipViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = _membershipService.Create(model);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Membership created.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
        }

        LoadDropdowns();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel(int memberId)
    {
        var result = _membershipService.Cancel(memberId);
        if (result.Succeeded)
            TempData["SuccessMessage"] = "Membership cancelled.";
        else
            TempData["ErrorMessage"] = result.Error;

        return RedirectToAction(nameof(Index));
    }

    private void LoadDropdowns()
    {
        ViewBag.Members = new SelectList(_membershipService.GetMemberOptions(), "Value", "Text");
        ViewBag.Plans = new SelectList(_membershipService.GetPlanOptions(), "Value", "Text");
    }
}
