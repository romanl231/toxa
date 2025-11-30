namespace Domain.Abstraction;

public interface IApplicationDbContext
{
    int SaveChangesAsync();
}
