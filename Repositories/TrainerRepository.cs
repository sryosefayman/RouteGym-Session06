using RouteGym.Data;
using RouteGym.Models;

namespace RouteGym.Repositories;

public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
{
    public TrainerRepository(GymDbContext context) : base(context)
    {
    }

    public bool EmailExists(string email, int? excludeId = null) =>
        _context.Trainers.Any(t => t.Email == email && (excludeId == null || t.Id != excludeId));

    public bool PhoneExists(string phone, int? excludeId = null) =>
        _context.Trainers.Any(t => t.Phone == phone && (excludeId == null || t.Id != excludeId));

    public bool HasSessions(int trainerId) =>
        _context.Sessions.Any(s => s.TrainerId == trainerId);
}
