using Microsoft.AspNetCore.Mvc.Rendering;
using RouteGym.ViewModels;

namespace RouteGym.Services;

public interface IMembershipService
{
    IEnumerable<MembershipViewModel> GetCurrent();
    IEnumerable<SelectListItem> GetMemberOptions();
    IEnumerable<SelectListItem> GetPlanOptions();
    ServiceResult Create(CreateMemberShipViewModel model);
    ServiceResult Cancel(int memberId);
}
