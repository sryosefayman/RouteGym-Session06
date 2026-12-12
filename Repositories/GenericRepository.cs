using Microsoft.EntityFrameworkCore;
using RouteGym.Data;

namespace RouteGym.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{

    protected readonly GymDbContext _context;
    protected readonly DbSet<T> _set;

    public GenericRepository(GymDbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public IEnumerable<T> GetAll() => _set.AsNoTracking().ToList();

    public T? GetById(int id) => _set.Find(id);

    public void Add(T entity) => _set.Add(entity);

    public void Update(T entity) => _set.Update(entity);

    public void Remove(T entity) => _set.Remove(entity);

    public int Save() => _context.SaveChanges();
}
