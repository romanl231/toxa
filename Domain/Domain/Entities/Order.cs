using Domain.Abstraction;
using Domain.Aggregates;
using Domain.Enums;

namespace Domain.Entities;

public class Order : Entity<Guid>
{
    private Order(
        Guid id,
        Guid clientId,
        DateTime createdAt,
        OrderStatus status,
        Guid seatId
        ) : base(id)
    {
        CreatedAt = createdAt;
        Status = status;
        SeatId = seatId;
    }
    
    public DateTime CreatedAt { get; private set; }
    public OrderStatus Status { get; private set; }
    public Guid ClientId { get; private set; }
    public Guid SeatId { get; private set; }
    public Client  Client { get; private set; }
    public IReadOnlyCollection<Seat> Seats => _seats.AsReadOnly();
    private readonly List<Seat> _seats = new();
    
    
    public static Order CreateNew(Guid seatId, Guid clientId)
    {
        return new Order(Guid.NewGuid(), clientId, DateTime.Now, OrderStatus.Pending, seatId);
    }
    
    public Order Create(Guid orderId, Guid clientId, DateTime time, OrderStatus status, Guid seatId) =>
        new Order(orderId, clientId, time, status, seatId);
    
    public void UpdateStatus(OrderStatus status)
    {
        Status = status;
    }

    public void AddSeat(Seat seat)
    {
        _seats.Add(seat);
    }
}
