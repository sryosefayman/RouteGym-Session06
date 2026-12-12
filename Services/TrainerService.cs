using AutoMapper;
using RouteGym.Models;
using RouteGym.Repositories;
using RouteGym.ViewModels;

namespace RouteGym.Services;

public interface ITrainerService
{
    IEnumerable<TrainerViewModel> GetAll();
    TrainerViewModel? GetDetails(int id);
    TrainerToUpdateViewModel? GetForEdit(int id);
    ServiceResult Create(CreateTrainerViewModel model);
    ServiceResult Update(int id, TrainerToUpdateViewModel model);
    ServiceResult Delete(int id);
}

public class TrainerService : ITrainerService
{
    private readonly ITrainerRepository _repository;
    private readonly IMapper _mapper;

    public TrainerService(ITrainerRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public IEnumerable<TrainerViewModel> GetAll() =>
        _mapper.Map<IEnumerable<TrainerViewModel>>(_repository.GetAll().OrderBy(t => t.Name));

    public TrainerViewModel? GetDetails(int id)
    {
        var trainer = _repository.GetById(id);
        return trainer is null ? null : _mapper.Map<TrainerViewModel>(trainer);
    }

    public TrainerToUpdateViewModel? GetForEdit(int id)
    {
        var trainer = _repository.GetById(id);
        return trainer is null ? null : _mapper.Map<TrainerToUpdateViewModel>(trainer);
    }

    public ServiceResult Create(CreateTrainerViewModel model)
    {
        if (_repository.EmailExists(model.Email))
            return ServiceResult.Fail(nameof(model.Email), "This email is already used by another trainer.");
        if (_repository.PhoneExists(model.Phone))
            return ServiceResult.Fail(nameof(model.Phone), "This phone is already used by another trainer.");

        _repository.Add(_mapper.Map<Trainer>(model));
        _repository.Save();
        return ServiceResult.Ok();
    }

    public ServiceResult Update(int id, TrainerToUpdateViewModel model)
    {
        var trainer = _repository.GetById(id);
        if (trainer is null) return ServiceResult.Fail(null, "Trainer not found.");

        if (_repository.EmailExists(model.Email, id))
            return ServiceResult.Fail(nameof(model.Email), "This email is already used by another trainer.");
        if (_repository.PhoneExists(model.Phone, id))
            return ServiceResult.Fail(nameof(model.Phone), "This phone is already used by another trainer.");

        _mapper.Map(model, trainer);
        _repository.Save();
        return ServiceResult.Ok();
    }

    public ServiceResult Delete(int id)
    {
        var trainer = _repository.GetById(id);
        if (trainer is null) return ServiceResult.Fail(null, "Trainer not found.");

        if (_repository.HasSessions(id))
            return ServiceResult.Fail(null, "This trainer has sessions on record, so they can't be deleted.");

        _repository.Remove(trainer);
        _repository.Save();
        return ServiceResult.Ok();
    }
}
