using Domain.Abstraction;
using Domain.Aggregates;

namespace Domain.Entities;

public class Ticket : Entity<Guid>
{
    private Ticket(Guid id, string name, Guid sessionId) : base(id)
    {
        Name = name;
        SessionId = sessionId;
    }

    public string Name { get; private set; }
    public Guid SessionId { get; private set; }
    public Session Session { get; private set; }
    
    public static Ticket CreateNew(string name, Guid sessionId) => new Ticket(Guid.NewGuid(), name, sessionId);

    public static Ticket Create(Guid id, string name, Guid sessionId) => new Ticket(id, name, sessionId);
}
