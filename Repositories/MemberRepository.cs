using Microsoft.EntityFrameworkCore;
using RouteGym.Data;
using RouteGym.Models;

namespace RouteGym.Repositories;

public class MemberRepository : GenericRepository<Member>, IMemberRepository
{
    public MemberRepository(GymDbContext context) : base(context)
    {
    }

    public Member? GetByIdWithMemberships(int id) =>
        _context.Members
                .Include(m => m.Memberships)
                    .ThenInclude(ms => ms.Plan)
                .FirstOrDefault(m => m.Id == id);

    public bool EmailExists(string email, int? excludeId = null) =>
        _context.Members.Any(m => m.Email == email && (excludeId == null || m.Id != excludeId));

    public bool PhoneExists(string phone, int? excludeId = null) =>
        _context.Members.Any(m => m.Phone == phone && (excludeId == null || m.Id != excludeId));
}
