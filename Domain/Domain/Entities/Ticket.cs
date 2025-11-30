using Domain.Abstraction;

namespace Domain.Entities;

public class Ticket : Entity<Guid>
{
    private Ticket(Guid id, string name) : base(id)
    {
        Name = name;
    }

    public string Name { get; private set; }

    public static Ticket CreateNew(string name) => new Ticket(Guid.NewGuid(), name);

    public static Ticket Create(Guid id, string name) => new Ticket(id, name);
}
