using Domain.Abstraction;
using Domain.Entities;
using Domain.Enums;

namespace Domain.Aggregates;

public class Session : AggregateRoot<Guid>
{
    private Session(Guid id, Hall hall, Movie movie, DateTime startAt, DateTime endAt, SessionStatus status) : base(id)
    {
        Hall = hall;
        Movie = movie;
        StartAt = startAt;
        EndAt = endAt;
        Status = status;
    }

    public SessionStatus Status { get; private set; }
    public Hall Hall { get; private set; }
    public Movie Movie { get; private set; }
    public DateTime StartAt { get; private set; }
    public DateTime EndAt { get; private set; }

    public IReadOnlyCollection<Ticket> Tickets => _tickets.AsReadOnly();
    private readonly List<Ticket> _tickets = new();
    
    public void AddTicket(Ticket ticket) => _tickets.Add(ticket);

    private void InitTickets(List<Ticket> tickets) => _tickets.AddRange(tickets);

    public static Session Create(Guid id, Hall hall, Movie movie, DateTime startAt, DateTime endAt, SessionStatus status, List<Ticket> tickets)
    {
        var session = new Session(id, hall, movie, startAt, endAt, status);
        session.InitTickets(tickets);
        return session;
    }

    public static Session CreateNew(Hall hall, Movie movie, DateTime startAt, DateTime endAt) =>
        new Session(Guid.NewGuid(), hall, movie, startAt, endAt, SessionStatus.Open);
    
    public void UpdateStatus(SessionStatus status)
    {
        Status = status;
    }
}
