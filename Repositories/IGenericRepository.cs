using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Repositories;

public interface IGenericRepository<T, TContext>
    where T : class
    where TContext : DbContext
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task SaveChangesAsync();
    IQueryable<T> Query();

}