using RouteGym.Models;

namespace RouteGym.Repositories;

public interface IMemberRepository : IGenericRepository<Member>
{

    Member? GetByIdWithMemberships(int id);

    bool EmailExists(string email, int? excludeId = null);
    bool PhoneExists(string phone, int? excludeId = null);
}
