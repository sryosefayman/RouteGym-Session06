using RouteGym.Data;
using RouteGym.Models;

namespace RouteGym.Repositories;

public class PlanRepository : GenericRepository<Plan>, IPlanRepository
{
    public PlanRepository(GymDbContext context) : base(context)
    {
    }

    public bool HasCurrentMemberships(int planId) =>
        _context.Memberships.Any(ms => ms.PlanId == planId && ms.EndDate > DateTime.Now);

    public IEnumerable<Plan> GetActive() =>
        _context.Plans.Where(p => p.IsActive).OrderBy(p => p.Name).ToList();
}
