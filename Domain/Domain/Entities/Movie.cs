using Domain.Abstraction;

namespace Domain.Entities;

public class Movie : Entity<Guid>
{
    private Movie(Guid id, string name) : base(id)
    {
        Name = name;
    }
    
    public string Name { get; private set; }
    
    public static Movie CreateNew(string name) => new Movie(Guid.NewGuid(), name);
    
    public static Movie Create(Guid id, string name) => new Movie(id, name);
}
