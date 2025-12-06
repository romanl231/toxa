using Domain.Abstraction;
using Domain.Aggregates;

namespace Domain.Repositories;

public interface ISessionRepository : IRepository<Session, Guid> { }
