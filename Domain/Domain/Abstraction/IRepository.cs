namespace Domain.Abstraction;

public interface IRepository<T, TId> where T : AggregateRoot<TId>
{
    T? GetById(TId id);
    void Add(T entity);
    void Update(T entity);
    void Remove(T entity);
}

