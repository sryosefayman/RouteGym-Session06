using AutoMapper;
using RouteGym.Models;
using RouteGym.Repositories;
using RouteGym.ViewModels;

namespace RouteGym.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _repository;
    private readonly IMapper _mapper;

    public MemberService(IMemberRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public IEnumerable<MemberViewModel> GetAll() =>
        _mapper.Map<IEnumerable<MemberViewModel>>(_repository.GetAll().OrderBy(m => m.Name));

    public MemberDetailsViewModel? GetDetails(int id)
    {
        var member = _repository.GetByIdWithMemberships(id);
        return member is null ? null : _mapper.Map<MemberDetailsViewModel>(member);
    }

    public UpdateMemberViewModel? GetForEdit(int id)
    {
        var member = _repository.GetByIdWithMemberships(id);
        return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
    }

    public ServiceResult Create(CreateMemberViewModel model)
    {

        if (_repository.EmailExists(model.Email))
            return ServiceResult.Fail(nameof(model.Email), "This email is already used by another member.");
        if (_repository.PhoneExists(model.Phone))
            return ServiceResult.Fail(nameof(model.Phone), "This phone is already used by another member.");

        byte[]? photo = null;
        if (model.PhotoFile is { Length: > 0 })
        {
            var ext = Path.GetExtension(model.PhotoFile.FileName).ToLowerInvariant();
            if (ext is not (".jpg" or ".jpeg" or ".png"))
                return ServiceResult.Fail(nameof(model.PhotoFile), "Photo must be a JPG or PNG file.");
            if (model.PhotoFile.Length > 5 * 1024 * 1024)
                return ServiceResult.Fail(nameof(model.PhotoFile), "Photo can't be bigger than 5 MB.");

            using var stream = new MemoryStream();
            model.PhotoFile.CopyTo(stream);
            photo = stream.ToArray();
        }

        var member = _mapper.Map<Member>(model);
        member.Photo = photo;
        _repository.Add(member);
        _repository.Save();
        return ServiceResult.Ok();
    }

    public ServiceResult Update(int id, UpdateMemberViewModel model)
    {
        var member = _repository.GetByIdWithMemberships(id);
        if (member is null)
            return ServiceResult.Fail(null, "Member not found.");

        if (_repository.EmailExists(model.Email, id))
            return ServiceResult.Fail(nameof(model.Email), "This email is already used by another member.");
        if (_repository.PhoneExists(model.Phone, id))
            return ServiceResult.Fail(nameof(model.Phone), "This phone is already used by another member.");

        _mapper.Map(model, member);
        _repository.Save();
        return ServiceResult.Ok();
    }

    public ServiceResult Delete(int id)
    {
        var member = _repository.GetByIdWithMemberships(id);
        if (member is null)
            return ServiceResult.Fail(null, "Member not found.");

        if (member.Memberships.Any(ms => ms.EndDate > DateTime.Now))
            return ServiceResult.Fail(null, "This member has a current membership. Cancel it first.");

        _repository.Remove(member);
        _repository.Save();
        return ServiceResult.Ok();
    }

    public byte[]? GetPhoto(int id) => _repository.GetById(id)?.Photo;
}
