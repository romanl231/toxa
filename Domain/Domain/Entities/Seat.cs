using Domain.Abstraction;

namespace Domain.Entities;

public class Seat : Entity<int>
{
    private Seat(int id, string name, Guid orderId) : base(id)
    {
        Name = name;
        OrderId = orderId;
    }
    
    public string Name { get; private set; }
    public Guid OrderId { get; private set; }
    
    public static Seat Create(int id, string name,  Guid orderId) =>
        new Seat(id, name,  orderId);
}
