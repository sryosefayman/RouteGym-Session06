using Microsoft.AspNetCore.Mvc;
using RouteGym.Services;
using RouteGym.ViewModels;

namespace RouteGym.Controllers;

public class MemberController : Controller
{
    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public IActionResult Index()
    {
        return View(_memberService.GetAll());
    }

    public IActionResult Details(int id)
    {
        var member = _memberService.GetDetails(id);
        if (member is null) return NotFoundRedirect();
        return View(member);
    }

    public IActionResult Create()
    {
        return View(new CreateMemberViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateMemberViewModel model)
    {

        if (!ModelState.IsValid)
            return View(model);

        var result = _memberService.Create(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
            return View(model);
        }

        TempData["SuccessMessage"] = $"Member \"{model.Name}\" added.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var member = _memberService.GetForEdit(id);
        if (member is null) return NotFoundRedirect();
        return View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, UpdateMemberViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = _memberService.Update(id, model);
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

        TempData["SuccessMessage"] = "Member updated.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var member = _memberService.GetDetails(id);
        if (member is null) return NotFoundRedirect();
        return View(member);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var result = _memberService.Delete(id);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Member deleted.";
            return RedirectToAction(nameof(Index));
        }

        TempData["ErrorMessage"] = result.Error;
        return RedirectToAction(nameof(Details), new { id });
    }

    public IActionResult Picture(int id)
    {
        var photo = _memberService.GetPhoto(id);
        if (photo is null || photo.Length == 0) return NotFound();

        var isPng = photo.Length > 4 && photo[0] == 0x89 && photo[1] == 0x50 && photo[2] == 0x4E && photo[3] == 0x47;
        return File(photo, isPng ? "image/png" : "image/jpeg");
    }

    private IActionResult NotFoundRedirect()
    {
        TempData["ErrorMessage"] = "Member not found.";
        return RedirectToAction(nameof(Index));
    }
}
