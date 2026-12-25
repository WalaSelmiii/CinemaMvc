using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Repositories;

public class GenericRepository<T, TContext> : IGenericRepository<T, TContext>
    where T : class
    where TContext : DbContext
{
    private readonly TContext _context;
    private readonly DbSet<T> _set;

    public GenericRepository(TContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public Task<List<T>> GetAllAsync() => _set.ToListAsync();
    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
    public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate) => _set.Where(predicate).ToListAsync();
    public async Task AddAsync(T entity) => await _set.AddAsync(entity);
    public void Update(T entity) => _set.Update(entity);
    public void Remove(T entity) => _set.Remove(entity);
    public Task SaveChangesAsync() => _context.SaveChangesAsync();
    public IQueryable<T> Query() => _set;
}