using Domain.Abstraction;

namespace Domain.Entities;

public class Hall : Entity<Guid>
{
    private Hall(Guid id, string name, Guid sessionId) : base(id)
    {
        Name = name;
        SessionId = sessionId;
    }
    
    public string Name { get; private set; }
    public Guid  SessionId { get; private set; }
    public IReadOnlyCollection<Seat> Seats => _seats.AsReadOnly();
    
    private readonly List<Seat> _seats = new();
    
    public void AddSeat(Seat seat) => _seats.Add(seat);
    private void InitSeats(List<Seat> seats) => _seats.AddRange(seats);
    
    public static Hall CreateNew(string name, Guid sessionId) =>
        new Hall(Guid.NewGuid(), name, sessionId);

    public static Hall Create(Guid id, string name, List<Seat> seats, Guid  sessionId)
    {
        var hall = new Hall(id, name, sessionId);
        hall.InitSeats(seats);
        return hall;
    }
}
