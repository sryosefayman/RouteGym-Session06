using RouteGym.ViewModels;

namespace RouteGym.Services;

public record ServiceResult(bool Succeeded, string? Field = null, string? Error = null)
{
    public static ServiceResult Ok() => new(true);
    public static ServiceResult Fail(string? field, string error) => new(false, field, error);
}

public interface IMemberService
{
    IEnumerable<MemberViewModel> GetAll();
    MemberDetailsViewModel? GetDetails(int id);
    UpdateMemberViewModel? GetForEdit(int id);
    ServiceResult Create(CreateMemberViewModel model);
    ServiceResult Update(int id, UpdateMemberViewModel model);
    ServiceResult Delete(int id);

    byte[]? GetPhoto(int id);
}
