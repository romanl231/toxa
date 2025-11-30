namespace Domain.Abstraction;

public interface IUnitOfWork
{
    int SaveChangesAsync();
}

