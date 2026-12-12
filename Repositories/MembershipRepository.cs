using Microsoft.EntityFrameworkCore;
using RouteGym.Data;
using RouteGym.Models;

namespace RouteGym.Repositories;

public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
{
    public MembershipRepository(GymDbContext context) : base(context)
    {
    }

    public IEnumerable<Membership> GetCurrentWithDetails() =>
        _context.Memberships
                .AsNoTracking()
                .Include(ms => ms.Member)
                .Include(ms => ms.Plan)
                .Where(ms => ms.EndDate > DateTime.Now)
                .OrderBy(ms => ms.EndDate)
                .ToList();

    public Membership? GetCurrentForMember(int memberId) =>
        _context.Memberships
                .Where(ms => ms.MemberId == memberId && ms.EndDate > DateTime.Now)
                .OrderBy(ms => ms.StartDate)
                .FirstOrDefault();

    public IEnumerable<Member> GetMembersWithoutCurrentMembership() =>
        _context.Members
                .Where(m => !m.Memberships.Any(ms => ms.EndDate > DateTime.Now))
                .OrderBy(m => m.Name)
                .ToList();
}
