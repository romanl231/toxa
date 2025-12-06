using Domain.Abstraction;
using Domain.Aggregates;

using Microsoft.EntityFrameworkCore;

namespace Domain.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly IApplicationDbContext _context;
    private readonly DbSet<Client> _dbSet;

    public ClientRepository(IApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Clients;
    }

    public Client? GetById(Guid id)
    {
        return _dbSet
            .Include(x => x.Orders)
            .FirstOrDefault(x => x.Id == id);
    }
    
    public void Add(Client client)
    {
        _dbSet.Add(client);
    }

    public void Update(Client client)
    {
        _dbSet.Update(client);
    }

    public void Remove(Client client)
    {
        _dbSet.Remove(client);
    }
}

