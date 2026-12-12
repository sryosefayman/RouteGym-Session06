using AutoMapper;
using Microsoft.AspNetCore.Mvc.Rendering;
using RouteGym.Models;
using RouteGym.Repositories;
using RouteGym.ViewModels;

namespace RouteGym.Services;

public interface ISessionService
{
    IEnumerable<SessionViewModel> GetAll();
    SessionViewModel? GetDetails(int id);
    UpdateSessionViewModel? GetForEdit(int id);
    IEnumerable<SelectListItem> GetTrainerOptions();
    ServiceResult Create(CreateSessionViewModel model);
    ServiceResult Update(int id, UpdateSessionViewModel model);
    ServiceResult Delete(int id);
}

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessions;
    private readonly ITrainerRepository _trainers;
    private readonly IMapper _mapper;

    public SessionService(ISessionRepository sessions, ITrainerRepository trainers, IMapper mapper)
    {
        _sessions = sessions;
        _trainers = trainers;
        _mapper = mapper;
    }

    public IEnumerable<SessionViewModel> GetAll() =>
        _mapper.Map<IEnumerable<SessionViewModel>>(_sessions.GetAllWithTrainer());

    public SessionViewModel? GetDetails(int id)
    {
        var session = _sessions.GetByIdWithTrainer(id);
        return session is null ? null : _mapper.Map<SessionViewModel>(session);
    }

    public UpdateSessionViewModel? GetForEdit(int id)
    {
        var session = _sessions.GetById(id);

        if (session is null || session.StartDate <= DateTime.Now) return null;
        return _mapper.Map<UpdateSessionViewModel>(session);
    }

    public IEnumerable<SelectListItem> GetTrainerOptions() =>
        _trainers.GetAll()
                 .OrderBy(t => t.Name)
                 .Select(t => new SelectListItem($"{t.Name} ({t.Specialties})", t.Id.ToString()))
                 .ToList();

    public ServiceResult Create(CreateSessionViewModel model)
    {
        if (_trainers.GetById(model.TrainerId) is null)
            return ServiceResult.Fail(nameof(model.TrainerId), "Trainer not found.");

        var check = CheckDates(model.StartDate!.Value, model.EndDate!.Value);
        if (!check.Succeeded) return check;

        _sessions.Add(_mapper.Map<Session>(model));
        _sessions.Save();
        return ServiceResult.Ok();
    }

    public ServiceResult Update(int id, UpdateSessionViewModel model)
    {
        var session = _sessions.GetById(id);
        if (session is null) return ServiceResult.Fail(null, "Session not found.");
        if (session.StartDate <= DateTime.Now)
            return ServiceResult.Fail(null, "Only upcoming sessions can be edited.");

        if (_trainers.GetById(model.TrainerId) is null)
            return ServiceResult.Fail(nameof(model.TrainerId), "Trainer not found.");

        var check = CheckDates(model.StartDate!.Value, model.EndDate!.Value);
        if (!check.Succeeded) return check;

        _mapper.Map(model, session);
        _sessions.Save();
        return ServiceResult.Ok();
    }

    public ServiceResult Delete(int id)
    {
        var session = _sessions.GetById(id);
        if (session is null) return ServiceResult.Fail(null, "Session not found.");
        if (session.StartDate <= DateTime.Now)
            return ServiceResult.Fail(null, "Only upcoming sessions can be deleted.");

        _sessions.Remove(session);
        _sessions.Save();
        return ServiceResult.Ok();
    }

    private static ServiceResult CheckDates(DateTime start, DateTime end)
    {
        if (start <= DateTime.Now)
            return ServiceResult.Fail("StartDate", "Start must be in the future.");
        if (end <= start)
            return ServiceResult.Fail("EndDate", "End must be after start.");
        return ServiceResult.Ok();
    }
}
