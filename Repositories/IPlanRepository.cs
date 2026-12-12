using RouteGym.Models;

namespace RouteGym.Repositories;

public interface IPlanRepository : IGenericRepository<Plan>
{

    bool HasCurrentMemberships(int planId);

    IEnumerable<Plan> GetActive();
}
