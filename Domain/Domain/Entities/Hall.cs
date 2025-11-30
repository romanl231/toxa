using Domain.Abstraction;

namespace Domain.Entities;

public class Hall : Entity<Guid>
{
    private Hall(Guid id, string name) : base(id)
    {
        Name = name;
    }
    
    public string Name { get; private set; }
    public IReadOnlyCollection<Seat> Seats => _seats.AsReadOnly();
    
    private readonly List<Seat> _seats = new();
    
    public void AddSeat(Seat seat) => _seats.Add(seat);
    private void InitSeats(List<Seat> seats) => _seats.AddRange(seats);
    
    public static Hall CreateNew(string name) =>
        new Hall(Guid.NewGuid(), name);

    public static Hall Create(Guid id, string name, List<Seat> seats)
    {
        var hall = new Hall(id, name);
        hall.InitSeats(seats);
        return hall;
    }
}
