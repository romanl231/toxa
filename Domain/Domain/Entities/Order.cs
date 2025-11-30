using Domain.Abstraction;
using Domain.Enums;

namespace Domain.Entities;

public class Order : Entity<Guid>
{
    private Order(
        Guid id,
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
    public Guid SeatId { get; private set; }
    
    public static Order CreateNew(Guid seatId)
    {
        return new Order(Guid.NewGuid(), DateTime.Now, OrderStatus.Pending, seatId);
    }
    
    public Order Create(Guid orderId, DateTime time, OrderStatus status, Guid seatId) =>
        new Order(orderId, time, status, seatId);
    
    public void UpdateStatus(OrderStatus status)
    {
        Status = status;
    }
}
