using Microsoft.EntityFrameworkCore;
using RouteGym.Data;
using RouteGym.Models;

namespace RouteGym.Repositories;

public class SessionRepository : GenericRepository<Session>, ISessionRepository
{
    public SessionRepository(GymDbContext context) : base(context)
    {
    }

    public IEnumerable<Session> GetAllWithTrainer() =>
        _context.Sessions.AsNoTracking().Include(s => s.Trainer).OrderBy(s => s.StartDate).ToList();

    public Session? GetByIdWithTrainer(int id) =>
        _context.Sessions.Include(s => s.Trainer).FirstOrDefault(s => s.Id == id);
}
