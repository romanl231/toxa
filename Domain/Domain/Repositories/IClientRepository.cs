using Domain.Abstraction;
using Domain.Aggregates;

namespace Domain.Repositories;

public interface IClientRepository : IRepository<Client, Guid>
{ }
