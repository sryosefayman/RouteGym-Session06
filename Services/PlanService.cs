using AutoMapper;
using RouteGym.Repositories;
using RouteGym.ViewModels;

namespace RouteGym.Services;

public interface IPlanService
{
    IEnumerable<PlanViewModel> GetAll();
    UpdatePlanViewModel? GetForEdit(int id);
    ServiceResult Update(int id, UpdatePlanViewModel model);
    ServiceResult ToggleStatus(int id);
}

public class PlanService : IPlanService
{
    private readonly IPlanRepository _repository;
    private readonly IMapper _mapper;

    public PlanService(IPlanRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public IEnumerable<PlanViewModel> GetAll() =>
        _mapper.Map<IEnumerable<PlanViewModel>>(_repository.GetAll().OrderBy(p => p.Id));

    public UpdatePlanViewModel? GetForEdit(int id)
    {
        var plan = _repository.GetById(id);
        return plan is null ? null : _mapper.Map<UpdatePlanViewModel>(plan);
    }

    public ServiceResult Update(int id, UpdatePlanViewModel model)
    {
        var plan = _repository.GetById(id);
        if (plan is null) return ServiceResult.Fail(null, "Plan not found.");

        if (_repository.HasCurrentMemberships(id))
            return ServiceResult.Fail(null, "This plan has current memberships, so it can't be updated.");

        _mapper.Map(model, plan);
        _repository.Save();
        return ServiceResult.Ok();
    }

    public ServiceResult ToggleStatus(int id)
    {
        var plan = _repository.GetById(id);
        if (plan is null) return ServiceResult.Fail(null, "Plan not found.");

        if (plan.IsActive && _repository.HasCurrentMemberships(id))
            return ServiceResult.Fail(null, "This plan has current memberships, so it can't be deactivated.");

        plan.IsActive = !plan.IsActive;
        _repository.Save();
        return ServiceResult.Ok();
    }
}
