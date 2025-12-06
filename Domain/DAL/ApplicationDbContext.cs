using Domain.Abstraction;
using Domain.Aggregates;
using Domain.Entities;

using Microsoft.EntityFrameworkCore;

namespace DAL;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Hall> Halls => Set<Hall>();
    public DbSet<Movie> Movies => Set<Movie>();

    public int SaveChangesAsync() => base.SaveChanges();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        ConfigureSession(builder);
        ConfigureTicket(builder);
        ConfigureHall(builder);
        ConfigureMovie(builder);
    }
    
    private static void ConfigureClient(ModelBuilder builder)
    {
        var entity = builder.Entity<Client>();

        entity.HasKey(c => c.Id);

        entity.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(255);

        entity.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(255);

        // Orders: backing field "_orders"
        entity
            .HasMany<Order>("_orders")
            .WithOne(o => o.Client)
            .HasForeignKey(o => o.ClientId)
            .OnDelete(DeleteBehavior.Cascade);

        entity
            .Navigation("_orders")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    
    // ---------------------------
    // SESSION
    // ---------------------------
    private static void ConfigureSession(ModelBuilder builder)
    {
        var entity = builder.Entity<Session>();

        entity.HasKey(s => s.Id);

        // Map Hall reference (FK)
        entity
            .HasOne(s => s.Hall)
            .WithMany() // Hall does not own Sessions (DDD consistency)
            .HasForeignKey("HallId")
            .IsRequired();

        // Map Movie reference (FK)
        entity
            .HasOne(s => s.Movie)
            .WithMany()
            .HasForeignKey("MovieId")
            .IsRequired();

        // Map Tickets collection via backing field "_tickets"
        entity
            .HasMany<Ticket>("_tickets")
            .WithOne(t => t.Session)
            .HasForeignKey(t => t.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Tell EF to use private field for access
        entity
            .Navigation("_tickets")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        entity.Property(s => s.StartAt).IsRequired();
        entity.Property(s => s.EndAt).IsRequired();
        entity.Property(s => s.Status).IsRequired();
    }

    // ---------------------------
    // TICKET
    // ---------------------------
    private static void ConfigureTicket(ModelBuilder builder)
    {
        var entity = builder.Entity<Ticket>();

        entity.HasKey(t => t.Id);

        entity.Property(t => t.SessionId)
            .IsRequired();

        // Важливо: SessionId — FK вручну, щоб EF не створював shadow fields
        entity.HasOne(t => t.Session)
            .WithMany("_tickets")
            .HasForeignKey(t => t.SessionId);
    }

    // ---------------------------
    // HALL
    // ---------------------------
    private static void ConfigureHall(ModelBuilder builder)
    {
        var entity = builder.Entity<Hall>();

        entity.HasKey(h => h.Id);

        // приклад: у Hall можуть бути properties
        entity.Property(h => h.Name)
            .IsRequired()
            .HasMaxLength(200);
    }

    // ---------------------------
    // MOVIE
    // ---------------------------
    private static void ConfigureMovie(ModelBuilder builder)
    {
        var entity = builder.Entity<Movie>();

        entity.HasKey(m => m.Id);

        entity.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(300);
    }
}

