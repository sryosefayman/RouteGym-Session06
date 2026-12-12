using AutoMapper;
using Microsoft.AspNetCore.Mvc.Rendering;
using RouteGym.Models;
using RouteGym.Repositories;
using RouteGym.ViewModels;

namespace RouteGym.Services;

public class MembershipService : IMembershipService
{
    private readonly IMembershipRepository _repository;
    private readonly IMemberRepository _members;
    private readonly IPlanRepository _plans;
    private readonly IMapper _mapper;

    public MembershipService(IMembershipRepository repository, IMemberRepository members,
                             IPlanRepository plans, IMapper mapper)
    {
        _repository = repository;
        _members = members;
        _plans = plans;
        _mapper = mapper;
    }

    public IEnumerable<MembershipViewModel> GetCurrent() =>
        _mapper.Map<IEnumerable<MembershipViewModel>>(_repository.GetCurrentWithDetails());

    public IEnumerable<SelectListItem> GetMemberOptions() =>
        _repository.GetMembersWithoutCurrentMembership()
                   .Select(m => new SelectListItem(m.Name, m.Id.ToString()))
                   .ToList();

    public IEnumerable<SelectListItem> GetPlanOptions() =>
        _plans.GetActive()
              .Select(p => new SelectListItem($"{p.Name} - {p.DurationDays} days - {p.Price:N0} EGP", p.Id.ToString()))
              .ToList();

    public ServiceResult Create(CreateMemberShipViewModel model)
    {
        var member = _members.GetById(model.MemberId);
        if (member is null) return ServiceResult.Fail(nameof(model.MemberId), "Member not found.");

        var plan = _plans.GetById(model.PlanId);
        if (plan is null) return ServiceResult.Fail(nameof(model.PlanId), "Plan not found.");

        if (!plan.IsActive)
            return ServiceResult.Fail(nameof(model.PlanId), "Only active plans can be assigned.");
        if (model.StartDate.Date < DateTime.Today)
            return ServiceResult.Fail(nameof(model.StartDate), "Start date can't be in the past.");
        if (_repository.GetCurrentForMember(model.MemberId) is not null)
            return ServiceResult.Fail(nameof(model.MemberId), "This member already has a current membership.");

        _repository.Add(new Membership
        {
            MemberId = model.MemberId,
            PlanId = model.PlanId,
            StartDate = model.StartDate.Date,

            EndDate = model.StartDate.Date.AddDays(plan.DurationDays)
        });
        _repository.Save();
        return ServiceResult.Ok();
    }

    public ServiceResult Cancel(int memberId)
    {
        var membership = _repository.GetCurrentForMember(memberId);
        if (membership is null)
            return ServiceResult.Fail(null, "This member has no current membership.");

        if (membership.StartDate > DateTime.Now)
            _repository.Remove(membership);
        else
            membership.EndDate = DateTime.Now;

        _repository.Save();
        return ServiceResult.Ok();
    }
}
