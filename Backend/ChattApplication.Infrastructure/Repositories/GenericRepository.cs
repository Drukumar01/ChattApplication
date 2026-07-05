using ChattApplication.Domain.Entities;
using ChattApplication.Domain.Interfaces;
using ChattApplication.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;



namespace ChattApplication.Infrastructure.Repositories;


public class GenericRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;


public GenericRepository(AppDbContext context)
{
    _context = context;
    _dbSet = context.Set<T>();
}

public virtual async Task<T?> GetByIdAsync(Guid id)
    => await _dbSet.FindAsync(id);

public virtual async Task<IEnumerable<T>> GetAllAsync()
    => await _dbSet.ToListAsync();

public virtual async Task<IEnumerable<T>> FindAsync(
    System.Linq.Expressions.Expression<Func<T, bool>> predicate)
    => await _dbSet.Where(predicate).ToListAsync();

public virtual async Task AddAsync(T entity)
    => await _dbSet.AddAsync(entity);

public virtual async Task AddRangeAsync(IEnumerable<T> entities)
    => await _dbSet.AddRangeAsync(entities);

public virtual void Update(T entity)
    => _dbSet.Update(entity);

public virtual void Remove(T entity)
    => _dbSet.Remove(entity);

public virtual void RemoveRange(IEnumerable<T> entities)
    => _dbSet.RemoveRange(entities);

public virtual async Task<bool> ExistsAsync(
    System.Linq.Expressions.Expression<Func<T, bool>> predicate)
    => await _dbSet.AnyAsync(predicate);

public virtual async Task<int> CountAsync()
    => await _dbSet.CountAsync();

}