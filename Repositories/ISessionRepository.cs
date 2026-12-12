using RouteGym.Models;

namespace RouteGym.Repositories;

public interface ISessionRepository : IGenericRepository<Session>
{

    IEnumerable<Session> GetAllWithTrainer();
    Session? GetByIdWithTrainer(int id);
}
