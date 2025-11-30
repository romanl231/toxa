using Domain.Abstraction;
using Domain.Entities;

namespace Domain.Aggregates;

public class Client : AggregateRoot<Guid>
{
    private Client(Guid id, string email, string name) : base(id)
    {
        Email = email;
        Name = name;
    }

    public string Email { get; private set; }
    public string Name { get; private set; }
    public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();
    private readonly List<Order> _orders = new();

    public static Client CreateNew(string email, string name)
    {
        return new Client(Guid.NewGuid(), email, name);
    }

    public static Client Create(Guid id, string email, string name, List<Order> orders)
    {
        var client = new Client(id, email, name);
        client.InitOrders(orders);
        return client;
    }
    
    public void AddOrder(Order order) => _orders.Add(order);
    
    private void InitOrders(List<Order> orders)
    {
        _orders.AddRange(orders);
    }
}
