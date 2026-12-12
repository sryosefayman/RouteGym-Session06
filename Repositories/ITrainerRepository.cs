using RouteGym.Models;

namespace RouteGym.Repositories;

public interface ITrainerRepository : IGenericRepository<Trainer>
{
    bool EmailExists(string email, int? excludeId = null);
    bool PhoneExists(string phone, int? excludeId = null);

    bool HasSessions(int trainerId);
}
