using AppointmentManagementSystem.Backend.AppointmentApp.API.Data;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;

// Repository that connects repo pattern to database through dbcontext
public class EfRepository<T>(AppDbContext dbContext) : IRepository<T> where T : class
{
    // Get protected readonly for both dbset and appdbcontext
    protected readonly AppDbContext DbContext = dbContext;
    protected readonly DbSet<T> Set = dbContext.Set<T>();

    // Get task by id
    public virtual async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Set.FindAsync([id], cancellationToken);
    }

    // Gets all entities
    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Set.AsNoTracking().ToListAsync(cancellationToken);
    }

    // Adds an entity
    public virtual async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await Set.AddAsync(entity, cancellationToken);
    }

    // Updates an entity
    public virtual void Update(T entity) => Set.Update(entity);

    // Deletes an entity
    public virtual void Delete(T entity) => Set.Remove(entity);

    // Checks if entity exists 
    public virtual Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return Set.AnyAsync(entity => EF.Property<int>(entity, "Id") == id, cancellationToken);
    }
}
