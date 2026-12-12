using RouteGym.Models;

namespace RouteGym.Repositories;

public interface IMembershipRepository : IGenericRepository<Membership>
{

    IEnumerable<Membership> GetCurrentWithDetails();

    Membership? GetCurrentForMember(int memberId);

    IEnumerable<Member> GetMembersWithoutCurrentMembership();
}
