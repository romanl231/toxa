using Domain.Abstraction;
using Domain.Aggregates;

using Microsoft.EntityFrameworkCore;

namespace Domain.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly IApplicationDbContext _context;
    private readonly DbSet<Session> _dbSet;

    public SessionRepository(IApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Sessions;
    }

    public Session? GetById(Guid id)
    {
        return _dbSet
            .Include(s => s.Hall)
            .Include(s => s.Movie)
            .Include("_tickets") // backing field!
            .FirstOrDefault(s => s.Id == id);
    }

    public void Add(Session session)
    {
        _dbSet.Add(session);
    }

    public void Update(Session session)
    {
        _dbSet.Update(session);
    }

    public void Remove(Session session)
    {
        _dbSet.Remove(session);
    }
}

