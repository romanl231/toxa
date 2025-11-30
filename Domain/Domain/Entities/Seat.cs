using Domain.Abstraction;

namespace Domain.Entities;

public class Seat : Entity<int>
{
    private Seat(int id, string name) : base(id)
    {
        Name = name;
    }
    
    public string Name { get; private set; }

    public static Seat Create(int id, string name) =>
        new Seat(id, name);
}
