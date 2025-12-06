using Domain.Abstraction;

namespace Domain.Entities;

public class Movie : Entity<Guid>
{
    private Movie(Guid id, string name, Guid sessionId) : base(id)
    {
        Name = name;
        SessionId = sessionId;
    }
    
    public string Name { get; private set; }
    public Guid SessionId { get; private set; }
    
    public static Movie CreateNew(string name, Guid sessionId) => new Movie(Guid.NewGuid(), name, sessionId);
    
    public static Movie Create(Guid id, string name, Guid sessionId) => new Movie(id, name, sessionId);
}
