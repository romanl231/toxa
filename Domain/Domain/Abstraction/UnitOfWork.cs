namespace Domain.Abstraction;

public class EfUnitOfWork : IUnitOfWork
{
    private readonly IApplicationDbContext _context;

    public EfUnitOfWork(IApplicationDbContext context)
    {
        _context = context;
    }

    public int SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}

