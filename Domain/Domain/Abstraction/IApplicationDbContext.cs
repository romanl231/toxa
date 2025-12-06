using Domain.Aggregates;

using Microsoft.EntityFrameworkCore;

namespace Domain.Abstraction;

public interface IApplicationDbContext
{
    DbSet<Client> Clients { get; }
    DbSet<Session> Sessions { get; }
    
    int SaveChangesAsync();
}
